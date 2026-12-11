import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule, DatePipe } from '@angular/common';
import { GetCurrentUserResponse, ModifyUserRequest } from '../../models/profile.model';
import { ProfileService } from '../../services/profile.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-edit-profile',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './edit-profile.component.html',
  styleUrl: './edit-profile.component.css',
  providers: [DatePipe]
})
export class EditProfileComponent implements OnInit {
  fb = inject(FormBuilder);
  profileService = inject(ProfileService);
  datePipe = inject(DatePipe);

  profileForm: FormGroup | null = null;
  currentUser$: Observable<GetCurrentUserResponse> | null = null;

  saveSuccess = signal(false);
  saveError = signal(false);

  constructor() { }

  ngOnInit(): void {
    this.currentUser$ = this.profileService.getCurrentUser();

    this.currentUser$.subscribe(user => {
      const formattedDate = this.datePipe.transform(user.visitorProfile?.birthDate, 'yyyy-MM-dd');

      this.profileForm = this.fb.group({
        name: [user.firstName, Validators.required],
        lastName: [user.lastName, Validators.required],
        password: [user.password, Validators.required],
        dateOfBirth: [formattedDate, []],
      });

      if (user.visitorProfile !== null) {
        this.profileForm.addControl(
          'dateOfBirth',
          new FormControl('', Validators.required)
        );
      }
    });
  }

  onSubmit(): void {
    if (this.profileForm?.valid) {
      const modifyUserRequest: ModifyUserRequest = {
        firstName: this.profileForm.get('name')?.value,
        lastName: this.profileForm.get('lastName')?.value,
        password: this.profileForm.get('password')?.value,
        birthDate: this.profileForm.get('dateOfBirth')?.value,
      }
      this.profileService.modifyUser(modifyUserRequest).subscribe({
        next: () => {
          this.saveSuccess.set(true);
          this.saveError.set(false);
        },
        error: () => {
          this.saveSuccess.set(false);
          this.saveError.set(true);
        }
      });
    }
  }
}
