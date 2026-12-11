import { Component, OnInit, signal, inject, computed, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TicketService } from '../../services/ticket.service';
import { SpecialEventService } from '../../../../core/services/special-event.service';
import { GetEventResponse } from '../../../../core/models/special-event.model';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { BuyTicketRequest } from '../../models/ticket.model';
import { SystemTimeService } from '../../../time/services/system-time.service';

@Component({
  selector: 'app-buy-ticket',
  standalone: true,
  imports: [CommonModule, FormsModule, HasRoleDirective],
  templateUrl: './buy-ticket.component.html'
})
export class BuyTicketComponent implements OnInit {

  private ticketService = inject(TicketService);
  private eventService = inject(SpecialEventService);
  private timeService = inject(SystemTimeService);
  private router = inject(Router);

  ticketType = signal<'general' | 'event'>('general');
  ticketDate = signal<string>('');
  selectedEvent = signal<GetEventResponse | null>(null);
  successLock = signal(false);

  @Output() cancel = new EventEmitter<void>();
  @Output() bought = new EventEmitter<void>();

  selectedDateModel = '';
  selectedEventModel: GetEventResponse | null = null;

  events = signal<GetEventResponse[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  canBuy = computed(() => {
    if (this.ticketType() === 'general' && !this.ticketDate()) return false;
    if (this.ticketType() === 'event' && !this.selectedEvent()) return false;
    return true;
  });

  ngOnInit(): void {
    this.loadUpcomingEvents();
  }

  private loadUpcomingEvents(): void {
    this.eventService.getAll().subscribe({
      next: list => {
        this.timeService.getSystemTime().subscribe({
          next: time => {
            const minimumAvailableTime = new Date(time);
            minimumAvailableTime.setHours(minimumAvailableTime.getHours() - 4);
            const filtered = list.filter(e =>
              new Date(e.date) >= minimumAvailableTime);
            this.events.set(filtered);
          }
        })

      }
    });
  }

  setType(type: 'general' | 'event'): void {
    this.ticketType.set(type);

    if (type === 'general') {
      this.selectedEvent.set(null);
      this.selectedEventModel = null;
    }
  }

  onDateSelected(dateString: string) {
    if (!dateString) {
      this.ticketDate.set('');
      return;
    }

    this.ticketDate.set(dateString + "T00:00:00");
  }

  cancelBuy(): void {
    this.cancel.emit();
  }

  buy(): void {
    this.error.set(null);
    this.success.set(null);

    if (!this.canBuy()) return;

    this.loading.set(true);

    const body: BuyTicketRequest = {
      ticketDate: "",
      specialEventId: null,
    };

    if (this.ticketType() === 'general') {
      body.ticketDate = this.ticketDate();
    } else {
      body.ticketDate = this.selectedEvent()!.date;
      body.specialEventId = this.selectedEvent()!.id;
    }

    this.ticketService.buyTicket(body).subscribe({

      next: () => {
        this.loading.set(false);

        this.success.set("Ticket purchased successfully!");
        this.successLock.set(true);

        setTimeout(() => {
          this.ticketDate.set('');
          this.selectedEvent.set(null);
          this.ticketType.set('general');
          this.selectedDateModel = '';
          this.selectedEventModel = null;

          this.bought.emit();

          this.success.set(null);
          this.successLock.set(false);

          this.router.navigate(['/tickets'], { replaceUrl: true });
        }, 200);
      },

      error: (error: HttpErrorResponse) => {
        this.loading.set(false);

        const backendMsg = (error.error?.message || error.error)?.toString() ?? "";

        if (error.status === 409) {
          if (backendMsg.includes("Event has no capacity remaining")) {
            this.error.set("El evento no tiene cupos disponibles");
            return;
          }
          this.error.set("Invalid ticket data.");
          return;
        }

        if (error.status === 404) {
          this.error.set("El evento no existe.");
          return;
        }

        if (error.status === 403) {
          this.error.set("No tienes permiso para comprar entradas.");
          return;
        }

        this.error.set("No se pudo concretar la compra.");
      }
    });
  }
}
