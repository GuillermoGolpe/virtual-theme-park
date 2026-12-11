import { Component, inject, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../features/auth/services/auth.service';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { HasRoleDirective } from '../../directives/has-role.directive';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [ RouterModule, CommonModule, HasRoleDirective ],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  isAuthenticated$: Observable<boolean>;
  authService = inject(AuthService);

  constructor() {
    this.isAuthenticated$ = this.authService.isAuthenticated();
  }

  ngOnInit(): void {}

  logout(): void {
    this.authService.logout();
  }
}
