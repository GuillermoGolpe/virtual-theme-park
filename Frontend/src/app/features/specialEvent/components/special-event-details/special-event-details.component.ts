import { Component, Input, Output, EventEmitter, OnInit, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GetEventResponse } from '../../../../core/models/special-event.model';
import { AttractionResponse } from '../../../../core/models/attraction.model';
import { SpecialEventService } from '../../../../core/services/special-event.service';
import { AttractionService } from '../../../../core/services/attraction.service';
import { ValidationModalComponent, ValidationResult } from '../../../../shared/components/validation-modal/validation-modal.component';
import { BehaviorSubject } from 'rxjs';
import { ApiError } from '../../../attraction-access/models/access-control.model';

@Component({
  selector: 'app-special-event-details',
  standalone: true,
  imports: [CommonModule, ValidationModalComponent],
  templateUrl: './special-event-details.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SpecialEventDetailsComponent implements OnInit {

  @Input({ required: true }) eventId!: string;
  @Output() back = new EventEmitter<void>();

  private specialEventService = inject(SpecialEventService);
  private attractionService = inject(AttractionService);

  public validationResult$ = new BehaviorSubject<ValidationResult | null>(null);

  event = signal<GetEventResponse | null>(null);
  eventAttractions = signal<AttractionResponse[]>([]);
  allAttractions = signal<AttractionResponse[]>([]);
  dropdownOpen = signal(false);

  ngOnInit(): void {
    this.loadEvent();
    this.loadAttractionsForEvent();
    this.loadAllAttractions();
  }

  private loadEvent(): void {
    this.specialEventService.getById(this.eventId).subscribe({
      next: res => this.event.set(res)
    });
  }

  private loadAttractionsForEvent(): void {
    this.specialEventService.getAttractions(this.eventId).subscribe({
      next: list => this.eventAttractions.set(list ?? [])
    });
  }

  private loadAllAttractions(): void {
    this.attractionService.getAll().subscribe({
      next: list => this.allAttractions.set(list ?? [])
    });
  }

  toggleDropdown(): void {
    this.dropdownOpen.update(v => !v);
  }

  availableAttractions(): AttractionResponse[] {
    const all = this.allAttractions() ?? [];
    const current = this.eventAttractions() ?? [];

    const used = new Set(current.map(a => a.id));
    return all.filter(a => !used.has(a.id));
  }

  addAttraction(attractionId: string): void {
    this.specialEventService.addAttraction(this.eventId, attractionId).subscribe({
      next: () => {
        this.loadAttractionsForEvent(); // recarga solo la lista del evento
        this.dropdownOpen.set(false);
      },
      error: (err) => {
        const apiError = err.error as ApiError;
        this.validationResult$.next({
          success: false,
          title: 'Denegado',
          message: this.getErrorMessage(apiError),
        });
      }
    });
  }

  removeAttraction(attractionId: string): void {
    this.specialEventService.removeAttraction(this.eventId, attractionId).subscribe({
      next: () => {
        this.loadAttractionsForEvent(); // recarga lista completa
      }
    });
  }

  onBack(): void {
    this.back.emit();
  }

  closeModal(): void {
    this.validationResult$.next(null);
  }

  getErrorMessage(error: ApiError): string {
    switch (error.statusCode) {
      case 409:
        return 'La atraccion tiene un mantenimiento activo para la fecha del evento.';
      default:
        console.log(error);
        return 'Error desconocido. Intente nuevamente.';
    }
  }
}
