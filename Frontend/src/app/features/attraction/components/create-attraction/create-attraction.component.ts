import { Component, inject, OnInit, signal, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AttractionService } from '../../../../core/services/attraction.service';
import { CreateAttractionRequest } from '../../../../core/models/attraction.model';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-create-attraction',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HasRoleDirective,
    NgbDropdownModule,
  ],
  templateUrl: './create-attraction.component.html',
  styleUrl: './create-attraction.component.css'
})
export class CreateAttractionComponent implements OnInit {
  fb = inject(FormBuilder);
  attractionService = inject(AttractionService);

  @Output() cancel = new EventEmitter<void>();
  @Output() created = new EventEmitter<void>();

  attractionForm!: FormGroup;
  attractionTypes: string[] = ['Rollercoaster', 'Simulator', 'Show', 'InteractiveZone'];
  createSuccess = signal(false);
  createError = signal(false);
  isSubmitting = signal(false);


  ngOnInit(): void {
    this.attractionForm = this.fb.group({
      name: ['', Validators.required],
      type: ['', Validators.required],
      minAge: [0, [Validators.required, Validators.min(0)]],
      capacity: [0, [Validators.required, Validators.min(1)]],
      description: ['', Validators.required]
    });
  }

  onBack(): void {
    this.cancel.emit();
  }

  onSubmit(): void {
    if (this.attractionForm.invalid || this.isSubmitting()) return;
    if (this.attractionForm.valid) {
      this.isSubmitting.set(true);
      const createAttractionRequest: CreateAttractionRequest = this.attractionForm.value;

      this.attractionService.create(createAttractionRequest).subscribe({
        next: () => {
          this.createSuccess.set(true);
          this.createError.set(false);
          this.attractionForm.reset();

          setTimeout(() => {
            this.created.emit(); 
            this.isSubmitting.set(false);
          }, 1000);
        },
        error: () => {
          this.createSuccess.set(false);
          this.createError.set(true);
          this.isSubmitting.set(false);
        }
      });
    }
  }
}
