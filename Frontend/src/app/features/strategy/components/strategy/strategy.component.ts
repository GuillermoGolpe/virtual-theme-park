import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject, Observable, catchError, tap, of, finalize } from 'rxjs';

import { StrategyService } from '../../services/strategy.service';
import { Strategy } from '../../models/strategy.model'; 

import { AlertComponent } from '../../../../shared/components/alerts/alert.component';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-strategy-management',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    AlertComponent,
    HasRoleDirective
  ],
  templateUrl: './strategy.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StrategyManagementComponent implements OnInit {

  private strategyService = inject(StrategyService);
  private fb = inject(FormBuilder);

  public allStrategies$: Observable<Strategy[]>;
  public activeStrategy$ = new BehaviorSubject<Strategy | null>(null);
  
  public isLoading$ = new BehaviorSubject<boolean>(true);
  public isSubmitting$ = new BehaviorSubject<boolean>(false);
  
  public errorMessage$ = new BehaviorSubject<string | null>(null);
  public successMessage$ = new BehaviorSubject<string | null>(null);

  public strategyForm: FormGroup;

  constructor() {
    this.strategyForm = this.fb.group({
      strategyId: ['', [Validators.required]]
    });

    this.allStrategies$ = this.strategyService.getAllStrategies().pipe(
      catchError(() => {
        this.errorMessage$.next('Error al cargar la lista de estrategias.');
        return of([]);
      })
    );
  }

  ngOnInit(): void {
    this.loadActiveStrategy();
  }

  loadActiveStrategy(): void {
    this.isLoading$.next(true);
    this.strategyService.getActiveStrategy().pipe(
      tap(activeStrategy => {
        this.activeStrategy$.next(activeStrategy);
        if (activeStrategy) {
          this.strategyForm.patchValue({ strategyId: activeStrategy.id });
        }
      }),
      catchError(err => {
        this.errorMessage$.next('Error al obtener la estrategia activa.');
        return of(null);
      }),
      finalize(() => this.isLoading$.next(false))
    ).subscribe();
  }

  onSubmit(): void {
    if (this.strategyForm.invalid) return;

    this.isSubmitting$.next(true);
    this.successMessage$.next(null);
    this.errorMessage$.next(null);

    const newStrategyId = this.strategyForm.value.strategyId;

    this.strategyService.setActiveStrategy(newStrategyId).pipe(
      tap(newActiveStrategy => {
        this.successMessage$.next(`Estrategia actualizada a: ${newActiveStrategy.name}`);
        this.activeStrategy$.next(newActiveStrategy);
      }),
      catchError(err => {
        console.error(err);
        this.errorMessage$.next('Error al actualizar la estrategia.');
        return of(null);
      }),
      finalize(() => this.isSubmitting$.next(false))
    ).subscribe();
  }
}