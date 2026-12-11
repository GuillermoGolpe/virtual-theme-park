import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, OnInit, Output, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RewardsService } from '../../services/rewards.service';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { CreateRewardRequest } from '../../models/rewards.model';

@Component({
  selector: 'app-create-reward',
  standalone: true,
  imports: [ CommonModule, ReactiveFormsModule, HasRoleDirective, NgbDropdownModule ],
  templateUrl: './create-reward.component.html',
  styleUrl: './create-reward.component.css'
})
export class CreateRewardComponent implements OnInit {
  fb = inject(FormBuilder);
  rewardService = inject(RewardsService);

  @Output() cancel = new EventEmitter<void>();
  @Output() created = new EventEmitter<void>();

  rewardForm!: FormGroup;
  membershipLevels: string[] = ['Standard', 'Premium', 'VIP'];
  createSuccess = signal(false);
  createError = signal(false);

  ngOnInit(): void {
    this.rewardForm = this.fb.group({
      name: ['', Validators.required],
      description: ['', Validators.required],
      price: [0, Validators.required],
      stock: [0, Validators.required],
      requiredLevel: ['', Validators.required],
    });
  }

  onBack(): void {
    this.cancel.emit();
  }

  onSubmit(): void {
    if (this.rewardForm.valid) {
      this.rewardService.create(this.rewardForm.value).subscribe({
        next: () => {
          this.createSuccess.set(true);
          this.createError.set(false);
          this.rewardForm.reset();

          setTimeout(() => {
            this.created.emit();
          }, 1000);
        },
        error: () => {
          this.createSuccess.set(false);
          this.createError.set(true);
        }
      });
    }
  }
}
