import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { Attraction, UiIncident } from '../models/incident.model';
import { AttractionResponse } from '../../../core/models/attraction.model';

@Injectable({
  providedIn: 'root'
})
export class IncidentService {
  private http = inject(HttpClient);
  
  private attractionsApiUrl = `${environment.apiUrl}/attractions`;

  getAttractions(): Observable<Attraction[]> {
    return this.http.get<AttractionResponse[]>(this.attractionsApiUrl).pipe(
      map(responses => responses.map(att => ({
        id: att.id,
        name: att.name
      })))
    );
  }

  getActiveIncidents(): Observable<UiIncident[]> {
    return this.http.get<AttractionResponse[]>(this.attractionsApiUrl).pipe(
      map(attractions => {
        const allIncidents: UiIncident[] = [];
        
        for (const att of attractions) {
          if (att.activeIncidents && att.activeIncidents.length > 0) {
            for (const incident of att.activeIncidents) {
              allIncidents.push({
                attractionId: att.id,
                attractionName: att.name,
                description: incident.description,
                isMaintenance: incident.isMaintenance, 
              });
            }
          }
        }
        return allIncidents;
      })
    );
  }

  createIncident(attractionId: string, description: string): Observable<any> {
  const url = `${this.attractionsApiUrl}/${attractionId}/incidents`;
  
  return this.http.put(url, JSON.stringify(description), { 
    headers: { 'Content-Type': 'application/json' } 
  });
}

  resolveIncident(attractionId: string, description: string): Observable<void> {
    const url = `${this.attractionsApiUrl}/${attractionId}/incidents`;
    
    const params = new HttpParams().set('incident', description);
    
    return this.http.delete<void>(url, { params: params });
  }
}
