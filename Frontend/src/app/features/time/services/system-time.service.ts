import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { GetTimeResponse, SetTimeResponse } from '../models/system-time.model';

@Injectable({
  providedIn: 'root'
})
export class SystemTimeService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/time`;

  getSystemTime(): Observable<string> {
    return this.http.get<GetTimeResponse>(this.apiUrl).pipe(
      map(response => response.timeInFormat)
    );
  }

  setSystemTime(newTime: string): Observable<SetTimeResponse> {
    return this.http.post<SetTimeResponse>(
      this.apiUrl, 
      JSON.stringify(newTime), 
      { headers: { 'Content-Type': 'application/json' } }
    );
  }
}