import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { BuyTicketRequest, IdResponse, TicketResponse } from '../models/ticket.model';

@Injectable({ providedIn: 'root' })
export class TicketService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  buyTicket(request: BuyTicketRequest): Observable<IdResponse> {
    return this.http.post<IdResponse>(`${this.apiUrl}/tickets`, request);
  }

  getTickets(): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(`${this.apiUrl}/tickets`);
  }
}
