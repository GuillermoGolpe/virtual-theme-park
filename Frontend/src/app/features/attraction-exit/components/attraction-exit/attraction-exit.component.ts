import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Observable, BehaviorSubject, catchError, of, EMPTY, tap } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { AlertComponent } from '../../../../shared/components/alerts/alert.component';

import { ExitControlService } from '../../services/attraction-exit.service';
import { AttractionSelection } from '../../models/attraction-exit.model';

@Component({
  selector: 'app-exit-control',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HasRoleDirective,
    AlertComponent
  ],
  templateUrl: './attraction-exit.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AttractionExitComponent {

  private exitService = inject(ExitControlService);
  private fb = inject(FormBuilder);

  public attractions$: Observable<AttractionSelection[]>;
  public exitForm: FormGroup;
  
  public isLoading$ = new BehaviorSubject<boolean>(false);
  public errorMessage$ = new BehaviorSubject<string | null>(null);
  public successMessage$ = new BehaviorSubject<string | null>(null);

  constructor() {
    this.attractions$ = this.exitService.getAttractions().pipe(
      catchError(() => {
        this.errorMessage$.next('Error fatal: No se pudieron cargar las atracciones.');
        return of([]);
      })
    );

    this.exitForm = this.fb.group({
      attractionId: ['', [Validators.required]],
      visitorId: ['', [Validators.required, Validators.minLength(36), Validators.maxLength(36)]]
    });
  }
  
  onSubmit(): void {
    if (this.exitForm.invalid) {
      this.exitForm.markAllAsTouched();
      return;
    }
    
    this.errorMessage$.next(null);
    this.successMessage$.next(null);
    this.isLoading$.next(true);

    const formValue = this.exitForm.value;

    this.exitService.registerExit(formValue.attractionId, formValue.visitorId).pipe(
      tap(() => {
        this.isLoading$.next(false);
        this.successMessage$.next('Salida registrada exitosamente.');
        this.exitForm.reset();
        this.exitForm.get('attractionId')?.setValue('');
      }),
      catchError((err: HttpErrorResponse) => {
        this.isLoading$.next(false);
        
        this.errorMessage$.next(this.getErrorMessage(err));
        return EMPTY;
      })
    ).subscribe();
  }

  getErrorMessage(err: HttpErrorResponse): string {
    switch (err.status) {
      case 400: 
        if (err.error.message === "Non visitor cannot visit attraction")
          return "El usuario debe ser visitante";
        if (err.error.message === "Visitor that is not inside the selected attraction cannot leave attraction")
          return "El visitante no esta dentro de la atraccion seleccionada.";

        return `Datos invalidos. ${err.error.message}`;
      default: 
        return "Error desconocido al registrar la salida.";
    }
  }
}
