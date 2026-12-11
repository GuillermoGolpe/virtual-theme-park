import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { GetCurrentUserResponse, ModifyUserRequest } from '../models/profile.model';
import { IdResponse } from '../../../core/models/idResponse.model';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  constructor() { }

  getCurrentUser(): Observable<GetCurrentUserResponse> {
    return this.http.get<GetCurrentUserResponse>(`${this.apiUrl}/users/me`);
  }

  modifyUser(modifiedUser: ModifyUserRequest): Observable<IdResponse> {
    return this.http.put<IdResponse>(`${this.apiUrl}/users`, modifiedUser);
  }
}

