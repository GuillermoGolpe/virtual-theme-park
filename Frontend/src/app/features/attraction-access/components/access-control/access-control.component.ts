import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Observable, BehaviorSubject, switchMap, tap, catchError, of, EMPTY } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

import { AccessControlService } from '../../services/access-control.service';
import { AttractionSelection, AttractionDetails, ApiError } from '../../models/access-control.model';
import { ScanRequest } from '../../components/scanner-form/scanner-form.component';
import { ValidationResult } from '../../../../shared/components/validation-modal/validation-modal.component';

import { AlertComponent } from '../../../../shared/components/alerts/alert.component';
import { ValidationModalComponent } from '../../../../shared/components/validation-modal/validation-modal.component';
import { AttractionInfoComponent } from '../attraction-info/attraction-info.component';
import { ScannerFormComponent } from '../scanner-form/scanner-form.component';

@Component({
  selector: 'app-access-control',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    AlertComponent,
    ValidationModalComponent,
    AttractionInfoComponent,
    ScannerFormComponent,
    HasRoleDirective
  ],
  templateUrl: './access-control.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AccessControlComponent implements OnInit {

  private accessService = inject(AccessControlService);

  public attractions$: Observable<AttractionSelection[]>;
  public selectedAttractionDetails$ = new BehaviorSubject<AttractionDetails | null>(null);
  public validationResult$ = new BehaviorSubject<ValidationResult | null>(null);
  
  public selectedAttractionId = new BehaviorSubject<string>('');
  public isLoading$ = new BehaviorSubject<boolean>(false);
  public errorMessage$ = new BehaviorSubject<string | null>(null);

  constructor() {
    this.attractions$ = this.accessService.getAttractions().pipe(
      catchError(() => {
        this.errorMessage$.next('Error fatal: No se pudieron cargar las atracciones.');
        return of([]);
      })
    );
  }

  ngOnInit(): void {
    this.selectedAttractionId.pipe(
      tap(() => {
        this.errorMessage$.next(null);
        this.selectedAttractionDetails$.next(null);
      }),
      switchMap(id => {
        if (!id) {
          return EMPTY;
        }
        this.isLoading$.next(true);
        return this.accessService.getAttractionDetails(id).pipe(
          catchError(err => {
            this.errorMessage$.next('Error al cargar detalles de la atracción.');
            return EMPTY;
          })
        );
      }),
      tap(() => this.isLoading$.next(false))
    ).subscribe(details => {
      this.selectedAttractionDetails$.next(details);
    });
  }
  
  onAttractionChange(event: Event): void {
    const id = (event.target as HTMLSelectElement).value;
    this.selectedAttractionId.next(id);
  }

  onValidateToken(request: ScanRequest): void {
    const attractionId = this.selectedAttractionId.value;
    if (!attractionId) return;

    this.isLoading$.next(true);

    const byTicket = request.tokenType === 'QR'; 
    
    this.accessService.validateAccess(attractionId, request.token, byTicket).pipe(
      tap(() => {
        this.isLoading$.next(false);
        this.validationResult$.next({
          success: true,
          title: 'Acceso Permitido',
          message: 'El visitante puede ingresar a la atracción.'
        });
        this.refreshAttractionDetails();
      }),
      catchError((err: HttpErrorResponse) => {
        this.isLoading$.next(false);
        
        const apiError = err.error as ApiError;
        this.validationResult$.next({
          success: false,
          title: 'Acceso Denegado',
          message: this.getErrorMessage(apiError),
        });
        return EMPTY;
      })
    ).subscribe();
  }

  refreshAttractionDetails(): void {
    const currentId = this.selectedAttractionId.value;
    this.selectedAttractionId.next(currentId);
  }

  closeModal(): void {
    this.validationResult$.next(null);
  }

  getErrorMessage(error: ApiError): string {
    switch (error.statusCode) {
      case 400: 
        switch (error.message) {
          case 'Visitor who is already visiting attraction cannot visit another one':
            return 'Un visitante no puede entrar a dos atracciones a la vez';
          case 'Visitor does not have a valid ticket for this attraction':
            return 'Visitante no tiene un ticket valido para esta atraccion';
          case 'Visitor does not meet the minimum age requirement for this attraction':
            return 'Visitante no cumple con la edad requerida';
          default:
            console.log(error);
            return 'Error desconocido. Intente nuevamente.';
        }
      case 404:
        return 'No se pudo encontrar al visitante';
      case 409:
        return 'La atraccion tiene un incidente activo';
      default:
        console.log(error);
        return 'Error desconocido. Intente nuevamente.';
    }
  }
}
