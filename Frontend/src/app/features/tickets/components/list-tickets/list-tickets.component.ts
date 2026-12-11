import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, OnInit, Output } from '@angular/core';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { TicketService } from '../../services/ticket.service';
import { Observable } from 'rxjs';
import { TicketResponse } from '../../models/ticket.model';

@Component({
  selector: 'app-list-tickets',
  standalone: true,
  imports: [
    CommonModule,
    HasRoleDirective,
    NgbAccordionModule,
  ],
  templateUrl: './list-tickets.component.html',
  styleUrl: './list-tickets.component.css'
})
export class ListTicketsComponent implements OnInit {
  ticketService = inject(TicketService);

  tickets$: Observable<TicketResponse[]> | null = null;

  constructor() { }

  @Output() buyTicket = new EventEmitter<void>();

  buy(): void {
    this.buyTicket.emit();
  }

  ngOnInit(): void {
    this.tickets$ = this.ticketService.getTickets();
    this.tickets$.subscribe({
      error: (err) => console.log(err),
    });
  }

  reload(): void {
    this.tickets$ = this.ticketService.getTickets();
  } 
}
