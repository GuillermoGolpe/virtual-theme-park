import { Component, inject, OnInit } from '@angular/core';
import { GetUserResponse } from '../../models/users.model';
import { Observable } from 'rxjs';
import { UsersService } from '../../services/users.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-users-list',
  standalone: true,
  imports: [CommonModule, RouterModule, HasRoleDirective, NgbAccordionModule],
  templateUrl: './users-list.component.html',
  styleUrl: './users-list.component.css'
})
export class UsersListComponent implements OnInit {
  usersService = inject(UsersService);
  users$: Observable<GetUserResponse[]> | null = null;

  constructor() { }

  ngOnInit(): void {
    this.users$ = this.usersService.getUsers();
  }
}
