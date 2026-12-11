import { Component, Input, Output, EventEmitter, inject, ChangeDetectionStrategy, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Attraction, CreateIncidentRequest } from '../../models/incident.model';

@Component({
  selector: 'app-incident-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './incident-form.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IncidentFormComponent {
  @Input() attractions: Attraction[] | null = [];
  @Input() isLoading: boolean | null = false;

  @Output() submitIncident = new EventEmitter<CreateIncidentRequest>();

  private fb = inject(FormBuilder);
  public incidentForm: FormGroup;

  constructor() {
    this.incidentForm = this.fb.group({
      attractionId: ['', [Validators.required]],
      description: ['', [Validators.required, Validators.maxLength(250)]]
    });
  }
  
  onSubmit(): void {
    if (this.incidentForm.invalid) {
      this.incidentForm.markAllAsTouched();
      return;
    }
    
    this.submitIncident.emit(this.incidentForm.value);
    
    this.incidentForm.reset();
  }
}