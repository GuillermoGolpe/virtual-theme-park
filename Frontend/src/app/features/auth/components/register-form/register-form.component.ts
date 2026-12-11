import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CreateUserRequest } from '../../models/auth.model';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register-form',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './register-form.component.html',
  styleUrls: ['./register-form.component.css']
})
export class RegisterFormComponent {
  fb = inject(FormBuilder);
  authService = inject(AuthService);
  router = inject(Router);

  registerForm: FormGroup;
  registrationError: string | null = null;

  constructor() {
    this.registerForm = this.fb.group({
      name: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', Validators.required],
      password: ['', Validators.required],
      dateOfBirth: ['', Validators.required]
    });
  }

  get name() { return this.registerForm.get('name'); }
  get lastName() { return this.registerForm.get('lastName'); }
  get email() { return this.registerForm.get('email'); }
  get password() { return this.registerForm.get('password'); }
  get dateOfBirth() { return this.registerForm.get('dateOfBirth'); }

  onSubmit(): void {
    this.registrationError = null;
    if (this.registerForm.valid) {
      const userData: CreateUserRequest = this.registerForm.value;
      this.authService.register(userData).subscribe({
        next: (response) => {
          this.router.navigate(['/login']);
        },
        error: (error) => {
          if (error.status === 409) {
            this.registrationError = 'El correo electrónico ya está en uso. Por favor, elija otro.';
          } else {
            this.registrationError = 'Ocurrió un error durante el registro. Por favor, intente de nuevo.';
          }
        }
      });
    }
  }
}
