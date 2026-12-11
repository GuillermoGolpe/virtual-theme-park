import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AttractionSelection, AttractionDetails, AccessRequest } from '../models/access-control.model';

interface AttractionResponse {
  id: string;
  name: string;
  type: string;
  minAge: number;
  capacity: number;
  visitorCount: number;
  description: string | null;
  activeIncidents: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AccessControlService {
  private http = inject(HttpClient);
  private attractionsApiUrl = `${environment.apiUrl}/attractions`;

  getAttractions(): Observable<AttractionSelection[]> {
    return this.http.get<AttractionResponse[]>(this.attractionsApiUrl).pipe(
      map(responses => responses.map(att => ({
        id: att.id,
        name: att.name
      })))
    );
  }

  getAttractionDetails(id: string): Observable<AttractionDetails> {
    return this.http.get<AttractionResponse>(`${this.attractionsApiUrl}/${id}`).pipe(
      map(att => ({
        id: att.id,
        name: att.name,
        minAge: att.minAge,
        capacity: att.capacity,
        visitorCount: att.visitorCount
      }))
    );
  }

  validateAccess(attractionId: string, token: string, byTicket: boolean): Observable<any> {
    const url = `${this.attractionsApiUrl}/${attractionId}/visitors`;
    
    const body: AccessRequest = {
      id: token
    };

    const params = new HttpParams().set('byTicket', byTicket);
    
    return this.http.post(url, body, { params: params });
  }
}