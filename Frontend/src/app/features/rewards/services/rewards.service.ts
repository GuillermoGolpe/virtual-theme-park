import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { CreateRewardRequest, RewardResponse } from '../models/rewards.model';
import { IdResponse } from '../../../core/models/idResponse.model';

@Injectable({
  providedIn: 'root'
})
export class RewardsService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  constructor() { }

  getRewards(): Observable<RewardResponse[]> {
    return this.http.get<RewardResponse[]>(`${this.apiUrl}/rewards`);
  }

  redeem(rewardId: string): Observable<void> {
      return this.http.post<void>(`${this.apiUrl}/rewards/${rewardId}`, {});
  }

  create(request: CreateRewardRequest): Observable<IdResponse> {
      return this.http.post<IdResponse>(`${this.apiUrl}/rewards`, request);
  }
}
