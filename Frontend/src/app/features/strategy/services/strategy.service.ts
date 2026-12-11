import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { GetStrategyResponse, SetStrategyRequest, Strategy } from '../models/strategy.model';

@Injectable({
  providedIn: 'root'
})
export class StrategyService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/ranking`;

  getAllStrategies(): Observable<Strategy[]> {
    return this.http.get<GetStrategyResponse[]>(`${this.apiUrl}/strategies`).pipe(
      map(responses => responses.map(res => ({
        id: res.strategy, 
        name: res.strategy
      })))
    );
  }

  getActiveStrategy(): Observable<Strategy> {
    const params = new HttpParams().set('active', 'true');
    
    return this.http.get<GetStrategyResponse[]>(`${this.apiUrl}/strategies`, { params }).pipe(
      map(strategies => ({
        id: strategies[0].strategy,
        name: strategies[0].strategy
      }))
    );
  }

  setActiveStrategy(strategyId: string): Observable<Strategy> {
    const body: SetStrategyRequest = { 
      strategyType: strategyId 
    }; 
    
    return this.http.post<GetStrategyResponse>(this.apiUrl, body).pipe(
      map(res => ({
        id: res.strategy,
        name: res.strategy
      }))
    );
  }
}