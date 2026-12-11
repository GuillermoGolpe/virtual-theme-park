import { Component, EventEmitter, OnInit, Output, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SpecialEventService } from '../../../../core/services/special-event.service';
import { CreateSpecialEventRequest } from '../../../../core/models/special-event.model';

@Component({
  selector: 'app-create-special-event',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-special-event.component.html',
  styleUrls: ['./create-special-event.component.css']
})
export class CreateSpecialEventComponent implements OnInit {

  private fb = inject(FormBuilder);
  private eventService = inject(SpecialEventService);

  @Output() cancel = new EventEmitter<void>();
  @Output() created = new EventEmitter<void>();

  form!: FormGroup;
  success = signal(false);
  error = signal(false);
  isSubmitting = signal(false);


  ngOnInit(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.pattern(/^(?!\s*$).+/)]],
      additionalCost: [0, [Validators.required, Validators.min(0)]],
      capacity: [0, [Validators.required, Validators.min(1)]],
      date: ['', Validators.required]
    });
  }

  onBack(): void {
    this.cancel.emit();
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSubmitting()) return;

    this.isSubmitting.set(true);

    const req: CreateSpecialEventRequest = this.form.value;

    this.eventService.create(req).subscribe({
      next: () => {
        this.success.set(true);
        this.error.set(false);

        setTimeout(() => {
          this.created.emit();
          this.isSubmitting.set(false);
        }, 1000);      
      },
      error: () => {
        this.success.set(false);
        this.error.set(true);
        this.isSubmitting.set(false);
      }
    });
  }
}
