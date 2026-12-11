import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { DailyRankingResponse } from '../models/ranking.model';

@Injectable({
  providedIn: 'root'
})
export class RankingService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  constructor() { }

  getRankings(): Observable<DailyRankingResponse[]> {
    return this.http.get<DailyRankingResponse[]>(`${this.apiUrl}/ranking`);
  }
}

