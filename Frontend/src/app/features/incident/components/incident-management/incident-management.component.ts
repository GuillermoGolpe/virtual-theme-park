import { Component, OnInit, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Observable, BehaviorSubject, switchMap, tap, catchError, of, map, startWith } from 'rxjs';

import { IncidentService } from '../../services/incident.service';
import { Attraction, UiIncident, CreateIncidentRequest } from '../../models/incident.model';

import { IncidentFormComponent } from '../incident-form/incident-form.component';
import { IncidentListComponent } from '../incident-list/incident-list.component';
import { AlertComponent } from '../../../../shared/components/alerts/alert.component';

import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-incident-management',
  standalone: true,
  imports: [
    CommonModule, 
    IncidentFormComponent,
    IncidentListComponent,
    AlertComponent,
    HasRoleDirective
  ],
  templateUrl: './incident-management.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush 
})
export class IncidentManagementComponent implements OnInit {
  
  private incidentService = inject(IncidentService);

  public attractions$: Observable<Attraction[]>;
  public incidents$ = new BehaviorSubject<UiIncident[]>([]);
  
  public errorMessage$ = new BehaviorSubject<string | null>(null);
  public successMessage$ = new BehaviorSubject<string | null>(null);
  public isListLoading$ = new BehaviorSubject<boolean>(true);
  public isFormLoading$ = new BehaviorSubject<boolean>(false);
  
  private refreshTrigger$ = new BehaviorSubject<void>(undefined);

  constructor() {
    this.attractions$ = this.incidentService.getAttractions().pipe(
      catchError(() => {
        this.errorMessage$.next('Error fatal: No se pudieron cargar las atracciones.');
        return of([]); 
      })
    );
  }

  ngOnInit(): void {
    this.refreshTrigger$.pipe(
      tap(() => this.isListLoading$.next(true)),
      switchMap(() => 
        this.incidentService.getActiveIncidents().pipe(
          catchError(err => {
            this.errorMessage$.next('Error al cargar las incidencias activas.');
            return of([]);
          })
        )
      ),
      tap(() => this.isListLoading$.next(false))
    ).subscribe(incidents => {
      this.incidents$.next(incidents);
    });
  }

  onSubmitIncident(request: CreateIncidentRequest): void {
    this.clearMessages();
    this.isFormLoading$.next(true);
    
    this.incidentService.createIncident(request.attractionId, request.description).pipe(
      tap(() => {
        this.successMessage$.next('Incidencia reportada exitosamente.');
        this.refreshTrigger$.next();
      }),
      catchError(err => {
        this.errorMessage$.next('Error al reportar la incidencia. Intente nuevamente.');
        return of(null);
      }),
      tap(() => this.isFormLoading$.next(false))
    ).subscribe();
  }

  onResolveIncident(incident: UiIncident): void {
    this.clearMessages();

    this.incidentService.resolveIncident(incident.attractionId, incident.description).pipe(
      tap(() => {
        this.successMessage$.next('Incidencia marcada como resuelta.');
        this.refreshTrigger$.next();
      }),
      catchError(err => {
        this.errorMessage$.next('Error al resolver la incidencia.');
        return of(null);
      })
    ).subscribe();
  }

  clearMessages(): void {
    this.errorMessage$.next(null);
    this.successMessage$.next(null);
  }
}