import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AttractionResponse,
  IncidentRequest,
  ModifyAttractionParamsRequest,
  CreateAttractionRequest
} from '../models/attraction.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root' 
})
export class AttractionService {
  http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  constructor() { }

  getAll(): Observable<AttractionResponse[]> {
    return this.http.get<AttractionResponse[]>(`${this.apiUrl}/attractions`);
  }

  getById(id: string): Observable<AttractionResponse> {
    return this.http.get<AttractionResponse>(`${this.apiUrl}/attractions/${id}`);
  }

  create(body: CreateAttractionRequest): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(`${this.apiUrl}/attractions`, body);
  }

  update(id: string, body: ModifyAttractionParamsRequest): Observable<AttractionResponse> {
    return this.http.put<AttractionResponse>(`${this.apiUrl}/attractions/${id}`, body);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/attractions/${id}`);
  }

  addIncident(id: string, body: IncidentRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/attractions/${id}/incidents`, body);
  }

  removeIncident(id: string, body: IncidentRequest): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/attractions/${id}/incidents`, { body });
  }
}
