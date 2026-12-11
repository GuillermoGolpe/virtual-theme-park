import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

import { NumberUsesResponse } from '../models/report.model';
import { AttractionResponse } from '../../../core/models/attraction.model';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/attractions`; 

  constructor() { }

  getAllAttractions(): Observable<AttractionResponse[]> {
    return this.http.get<AttractionResponse[]>(this.apiUrl);
  }

  getReport(id: string, from: string, to: string): Observable<NumberUsesResponse> {
    const params = new HttpParams()
      .set('From', new Date(from).toISOString())
      .set('To', new Date(to).toISOString());

    return this.http.get<NumberUsesResponse>(`${this.apiUrl}/${id}/reports`, { params });
  }
}
