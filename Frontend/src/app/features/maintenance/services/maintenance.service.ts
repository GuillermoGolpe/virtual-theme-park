import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AttractionSelection, CreatePreventiveMaintenanceRequest } from '../models/maintenance.model';
import { AttractionResponse } from '../../../core/models/attraction.model';

@Injectable({
  providedIn: 'root'
})
export class MaintenanceService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/attractions`; 

  constructor() { }

  getAllAttractions(): Observable<AttractionSelection[]> {
    return this.http.get<AttractionResponse[]>(this.apiUrl).pipe(
      map(responses => responses.map(att => ({
        id: att.id,
        name: att.name
      })))
    );
  }

  addMaintenance(attractionId: string, request: CreatePreventiveMaintenanceRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/${attractionId}/preventinve-maintenances`, request);
  }
}
