import { Component, inject, Input, Output, EventEmitter, OnInit, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AttractionService } from '../../../../core/services/attraction.service';
import { ModifyAttractionParamsRequest, AttractionResponse } from '../../../../core/models/attraction.model';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-modify-attraction',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HasRoleDirective,
  ],
  templateUrl: './modify-attraction.component.html',
  styleUrl: './modify-attraction.component.css'
})
export class ModifyAttractionComponent implements OnInit {
  @Input() attraction: AttractionResponse | null = null;
  @Output() cancel = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();
  fb = inject(FormBuilder);
  attractionService = inject(AttractionService);

  attractionForm!: FormGroup;
  attractionTypes: string[] = ['Rollercoaster', 'Simulator', 'Show', 'InteractiveZone'];
  saveSuccess = signal(false);
  saveError = signal(false);
  isSubmitting = signal(false);

  attractionId!: string;

  ngOnInit(): void {
    if (!this.attraction) return;
    this.attractionForm = this.fb.group({
      name: [this.attraction.name, Validators.required],
      type: [this.attraction.type, Validators.required],
      minAge: [this.attraction.minAge, [Validators.required, Validators.min(0)]],
      capacity: [this.attraction.capacity, [Validators.required, Validators.min(1)]],
      description: [this.attraction.description, Validators.required]
    });
  }

  onSubmit(): void {
    if (!this.attraction || this.isSubmitting()) return;
    const req: ModifyAttractionParamsRequest = this.attractionForm.value;
    this.isSubmitting.set(true);

    this.attractionService.update(this.attraction.id, req).subscribe({
      next: () => {
        this.saveSuccess.set(true);
        this.saveError.set(false);
        setTimeout(() => {
            this.saved.emit(); 
            this.isSubmitting.set(false);
          }, 1000);
      },
      error: () => {
        this.saveError.set(true);
        this.saveSuccess.set(false);
        this.isSubmitting.set(false);
      },
    });
  }

  onBack(): void {
  this.cancel.emit();
  }
}
