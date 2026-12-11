import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject, catchError, tap, of, finalize, switchMap, forkJoin, map } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import { ReportService } from '../../services/report.service'; 
import { ApiError } from '../../models/report.model';

import { AlertComponent } from '../../../../shared/components/alerts/alert.component';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { AttractionResponse } from '../../../../core/models/attraction.model';

interface ReportItem {
  name: string;
  count: number | null;
  error?: string;
}

@Component({
  selector: 'app-general-report',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    AlertComponent,
    HasRoleDirective
  ],
  templateUrl: './reports.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class GeneralReportComponent {

  private reportService = inject(ReportService); 
  private fb = inject(FormBuilder);

  public reportForm: FormGroup;
  public isLoading$ = new BehaviorSubject<boolean>(false);
  public errorMessage$ = new BehaviorSubject<string | null>(null);
  public reportResults$ = new BehaviorSubject<ReportItem[] | null>(null);

  constructor() {
    this.reportForm = this.fb.group({
      from: ['', [Validators.required]],
      to: ['', [Validators.required]]
    });
  }

  onSubmit(): void {
    if (this.reportForm.invalid) {
      this.reportForm.markAllAsTouched();
      return;
    }

    this.isLoading$.next(true);
    this.errorMessage$.next(null);
    this.reportResults$.next(null); 

    const { from, to } = this.reportForm.value;

    this.reportService.getAllAttractions().pipe(
      switchMap((attractions: AttractionResponse[]) => {
        if (attractions.length === 0) {
          return of([]); 
        }

        const reportCalls$ = attractions.map(att => 
          this.reportService.getReport(att.id, from, to).pipe(
            map(response => ({
              name: att.name,
              count: response.numberUses
            })),
            catchError((err: HttpErrorResponse) => {
              const apiError = err.error as ApiError;
              return of({
                name: att.name,
                count: null,
                error: apiError.message || 'Error al cargar'
              });
            })
          )
        );

        return forkJoin(reportCalls$);
      }),
      tap((results: ReportItem[]) => {
        
        if (results.length > 0 && results[0].error) {
          
          const firstErrorMsg = results[0].error;
          
          if (this.isDateError(firstErrorMsg)) {
            this.errorMessage$.next("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.");
            this.reportResults$.next(null);
          } else {
            this.reportResults$.next(results);
          }
        } else {
          this.reportResults$.next(results);
        }
      }),
      catchError((err) => {
        this.errorMessage$.next('Error al obtener la lista de atracciones.');
        return of(null);
      }),
      finalize(() => this.isLoading$.next(false))
    ).subscribe();
  }

  private isDateError(errorMessage: string): boolean {
    const englishError = "from date must be earlier than to date";
    return errorMessage.toLowerCase().includes(englishError.toLowerCase());
  }
}
