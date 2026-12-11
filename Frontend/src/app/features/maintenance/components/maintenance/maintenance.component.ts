import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject, Observable, catchError, tap, of, finalize } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import { MaintenanceService } from '../../services/maintenance.service';
import { AttractionSelection, ApiError } from '../../models/maintenance.model';

import { AlertComponent } from '../../../../shared/components/alerts/alert.component';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-maintenance-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    AlertComponent,
    HasRoleDirective
  ],
  templateUrl: './maintenance.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MaintenancePageComponent implements OnInit {

  private maintenanceService = inject(MaintenanceService);
  private fb = inject(FormBuilder);

  public attractions$: Observable<AttractionSelection[]>;
  public maintenanceForm: FormGroup;

  public isLoading$ = new BehaviorSubject<boolean>(false);
  public errorMessage$ = new BehaviorSubject<string | null>(null);
  public successMessage$ = new BehaviorSubject<string | null>(null);

  constructor() {
    this.maintenanceForm = this.fb.group({
      attractionId: ['', [Validators.required]],
      date: ['', [Validators.required]],
      duration: [1, [Validators.required, Validators.min(1)]],
      description: ['', [Validators.required, Validators.maxLength(200)]]
    });

    this.attractions$ = this.maintenanceService.getAllAttractions().pipe(
      catchError(() => {
        this.errorMessage$.next('Error al cargar la lista de atracciones.');
        return of([]);
      })
    );
  }

  ngOnInit(): void {
  }

  onSubmit(): void {
    if (this.maintenanceForm.invalid) {
      this.maintenanceForm.markAllAsTouched();
      return;
    }

    this.isLoading$.next(true);
    this.errorMessage$.next(null);
    this.successMessage$.next(null);

    const formValue = this.maintenanceForm.value;

    const request = {
      date: formValue.date,
      duration: Number(formValue.duration),
      description: formValue.description
    };

    this.maintenanceService.addMaintenance(formValue.attractionId, request).pipe(
      tap(() => {
        this.successMessage$.next('Mantenimiento programado exitosamente.');
        this.maintenanceForm.reset();
        this.maintenanceForm.patchValue({
          attractionId: '',
          duration: 1
        });
      }),
      catchError((err: HttpErrorResponse) => {
        const apiError = err.error as ApiError;
        this.errorMessage$.next(apiError.message || 'Error al programar el mantenimiento.');
        return of(null);
      }),
      finalize(() => this.isLoading$.next(false))
    ).subscribe();
  }
}