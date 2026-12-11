import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { CreateUserRequest, GetUserResponse } from '../models/users.model';
import { IdResponse } from '../../../core/models/idResponse.model';

@Injectable({
  providedIn: 'root'
})
export class UsersService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  constructor() { }

  getUsers(): Observable<GetUserResponse[]> {
    return this.http.get<GetUserResponse[]>(`${this.apiUrl}/users`);
  }

  createUser(request: CreateUserRequest): Observable<IdResponse> {
    return this.http.post<IdResponse>(`${this.apiUrl}/users`, request);
  }
}
