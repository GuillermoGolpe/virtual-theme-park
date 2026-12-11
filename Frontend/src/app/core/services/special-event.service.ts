import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateSpecialEventRequest, GetEventResponse, IdResponse } from '../models/special-event.model';
import { AttractionResponse } from '../models/attraction.model';

@Injectable({ providedIn: 'root' })
export class SpecialEventService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  getAll(): Observable<GetEventResponse[]> {
    return this.http.get<GetEventResponse[]>(`${this.apiUrl}/specialevents`);
  }

  getById(id: string): Observable<GetEventResponse> {
    return this.http.get<GetEventResponse>(`${this.apiUrl}/specialevents/${id}`);
  }

  create(body: CreateSpecialEventRequest): Observable<IdResponse> {
    return this.http.post<IdResponse>(`${this.apiUrl}/specialevents`, body);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/specialevents/${id}`);
  }

  addAttraction(eventId: string, attractionId: string): Observable<void> {
    return this.http.post<void>(
      `${this.apiUrl}/specialevents/${eventId}/attractions`,
      { id: attractionId }
    );
  }

  removeAttraction(eventId: string, attractionId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/specialevents/${eventId}/attractions`,
      { params: { Id: attractionId } } // OJO: "Id" mayúscula
    );
  }

  getAttractions(eventId: string): Observable<AttractionResponse[]> {
    return this.http
      .get<{ attractions: AttractionResponse[] }>(
        `${this.apiUrl}/specialevents/${eventId}/attractions`
      )
      .pipe(map(r => r.attractions));
  }
}
