import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AttractionSelection, ExitRequest } from '../models/attraction-exit.model';

interface AttractionResponse {
  id: string;
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class ExitControlService {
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

  registerExit(attractionId: string, visitorId: string): Observable<any> {
    const url = `${this.attractionsApiUrl}/${attractionId}/visitors`;
    
    const params = new HttpParams().set('visitorNfc', visitorId);
    
    return this.http.delete(url, { params: params });
  }
}
