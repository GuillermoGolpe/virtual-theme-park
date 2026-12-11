import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CreateUserRequest } from '../../models/users.model';
import { UsersService } from '../../services/users.service';
import { Router, RouterModule } from '@angular/router';

import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { HttpErrorResponse } from '@angular/common/http';
import { EMPTY } from 'rxjs';

@Component({
  selector: 'app-create-user',
  standalone: true,
  imports: [
    CommonModule, 
    ReactiveFormsModule, 
    RouterModule, 
    HasRoleDirective,
    NgbDropdownModule,
  ],
  templateUrl: './create-user.component.html',
  styleUrl: './create-user.component.css'
})
export class CreateUserComponent implements OnInit {
  fb = inject(FormBuilder);
  usersService = inject(UsersService);
  router = inject(Router);

  userForm!: FormGroup;
  membershipTypes: string[] = ['Estándar', 'Premium', 'VIP'];
  createSuccess = signal(false);
  createError = signal(false);

  errorMessage = signal("Error al crear el usuario. Por favor, intente de nuevo.");

  constructor() { }

  ngOnInit(): void {
    this.userForm = this.fb.group({
      name: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', Validators.required],
      password: ['', Validators.required],
      isVisitor: [false],
      isOperator: [false],
      isAdmin: [false],
      dateOfBirth: [null],
      membrshipType: [null]
    });

    this.userForm.get('isVisitor')?.valueChanges.subscribe(isVisitor => {
      const dateOfBirthControl = this.userForm.get('dateOfBirth');
      const membershipControl = this.userForm.get('membrshipType');

      if (isVisitor) {
        dateOfBirthControl?.setValidators(Validators.required);
        membershipControl?.setValidators(Validators.required);
      } else {
        dateOfBirthControl?.clearValidators();
        membershipControl?.clearValidators();
        dateOfBirthControl?.setValue(null);
        membershipControl?.setValue(null);
      }
      dateOfBirthControl?.updateValueAndValidity();
      membershipControl?.updateValueAndValidity();
    });
  }

  get isVisitorSelected(): boolean {
    return this.userForm.get('isVisitor')?.value === true;
  }

  get selectedMembership(): string {
    return this.userForm.get('membrshipType')?.value || 'Seleccione un tipo...';
  }

  selectMembership(type: string): void {
    this.userForm.get('membrshipType')?.setValue(type);
  }

  onSubmit(): void {
    if (this.userForm.valid) {
      var createUserRequest: CreateUserRequest = this.userForm.value;
      createUserRequest.membrshipType = this.translateRequiredLevel(
          createUserRequest.membrshipType);
      
      this.usersService.createUser(createUserRequest).subscribe({
        next: () => {
          this.createSuccess.set(true);
          this.createError.set(false);
          this.userForm.reset();
          
          setTimeout(() => {
            this.router.navigate(['/list-users']);
          }, 2000);
        },
        error: (error: HttpErrorResponse) => {
          this.createSuccess.set(false);
          this.createError.set(true);

          switch (error.status) {
            case 409:
              this.errorMessage.set("Usuario con el email dado ya existe.");
          }

          return EMPTY;
        }
      });
    }
  }

  translateRequiredLevel(level: string | null): string {
    switch (level) {
      case 'Estándar':
        return 'Standard';
      case 'Premium':
        return "Premium";
      case 'VIP':
        return 'VIP';
    }
    return "Invalid";
  }
}
