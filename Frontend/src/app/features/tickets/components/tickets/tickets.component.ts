import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { ListTicketsComponent } from '../list-tickets/list-tickets.component';
import { BuyTicketComponent } from '../buy-ticket/buy-ticket.component';

@Component({
  selector: 'app-tickets',
  standalone: true,
  imports: [
    CommonModule,
    ListTicketsComponent,
    BuyTicketComponent,
  ],
  templateUrl: './tickets.component.html',
  styleUrl: './tickets.component.css'
})
export class TicketsComponent {
  isBuying = signal(false);

  onCancel(): void {
    this.isBuying.set(false);
  }

  onBuy(): void {
    this.isBuying.set(true);
  }
}

