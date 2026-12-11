import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common'; // Necesario para *ngIf, *ngFor, | date
import { UiIncident } from '../../models/incident.model';

@Component({
  selector: 'app-incident-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './incident-list.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IncidentListComponent {
  
  @Input() incidents: UiIncident[] | null = [];
  @Input() isLoading: boolean | null = false;

  @Output() resolveIncident = new EventEmitter<UiIncident>();

  onResolve(incident: UiIncident): void {
    this.resolveIncident.emit(incident);
  }
}