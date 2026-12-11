import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { jwtDecode } from 'jwt-decode';
import { environment } from '../../../../environments/environment';
import { LoginRequest, TokenResponse, CreateUserRequest, SignupResponse } from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  http = inject(HttpClient);
  private apiUrl = environment.apiUrl;
  private authState = new BehaviorSubject<boolean>(this.hasToken());
  // private roles = new BehaviorSubject<string[]>(this.getRolesFromToken());

  public roles = signal<string[]>([]);

  constructor() {
    this.roles.set(this.getRolesFromToken());
  }

  private hasToken(): boolean {
    return !!localStorage.getItem('token');
  }

  private getRolesFromToken(): string[] {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const decodedToken: any = jwtDecode(token);
        // return decodedToken.role || [];
        return decodedToken["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || [];
      } catch (error) {
        console.error('Error decoding token', error);
        return [];
      }
    }
    return [];
  }

  login(credentials: LoginRequest): Observable<TokenResponse> {
    return this.http.post<TokenResponse>(`${this.apiUrl}/auth/login`, credentials).pipe(
      tap(response => {
        if (response.token) {
          localStorage.setItem('token', response.token);
          this.authState.next(true);
          this.roles.set(this.getRolesFromToken());
        }
      })
    );
  }

  register(userData: CreateUserRequest): Observable<SignupResponse> {
    return this.http.post<SignupResponse>(`${this.apiUrl}/users/signUp`, userData);
  }

  logout(): void {
    localStorage.removeItem('token');
    this.authState.next(false);
    this.roles.set([]);
  }

  isAuthenticated(): Observable<boolean> {
    return this.authState.asObservable();
  }
}
