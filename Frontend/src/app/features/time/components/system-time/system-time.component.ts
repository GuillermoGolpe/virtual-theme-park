import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject, catchError, tap, of, finalize } from 'rxjs';

import { SystemTimeService } from '../../services/system-time.service';
import { AlertComponent } from '../../../../shared/components/alerts/alert.component';

@Component({
  selector: 'app-system-time',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, AlertComponent],
  templateUrl: './system-time.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SystemTimeComponent implements OnInit {
  
  private timeService = inject(SystemTimeService);
  private fb = inject(FormBuilder);

  public currentTime$ = new BehaviorSubject<string>('Cargando...');
  public isLoading$ = new BehaviorSubject<boolean>(false);
  
  public successMessage$ = new BehaviorSubject<string | null>(null);
  public errorMessage$ = new BehaviorSubject<string | null>(null);

  public timeForm: FormGroup;

  constructor() {
    this.timeForm = this.fb.group({
      newTime: ['', [
        Validators.required,
        Validators.pattern(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}$/)
      ]]
    });
  }

  ngOnInit(): void {
    this.refreshTime();
  }

  refreshTime(): void {
    this.timeService.getSystemTime().pipe(
      tap(time => {
        this.currentTime$.next(time);
      }),
      catchError(() => {
        this.currentTime$.next('No disponible');
        this.errorMessage$.next('Error al conectar con el servicio de tiempo.');
        return of(null);
      })
    ).subscribe();
  }

  onSubmit(): void {
    if (this.timeForm.invalid) {
      this.timeForm.markAllAsTouched();
      return;
    }

    this.isLoading$.next(true);
    this.successMessage$.next(null);
    this.errorMessage$.next(null);

    const rawDate = this.timeForm.value.newTime;

    this.timeService.setSystemTime(rawDate).pipe(
      tap(() => {
        this.successMessage$.next(`Fecha actualizada correctamente a: ${rawDate}`);
        this.currentTime$.next(rawDate);
        this.timeForm.reset();
      }),
      catchError(err => {
        console.error(err);
        this.errorMessage$.next('Error al actualizar la fecha. Verifique que sea una fecha lógica.');
        return of(null);
      }),
      finalize(() => this.isLoading$.next(false))
    ).subscribe();
  }
}