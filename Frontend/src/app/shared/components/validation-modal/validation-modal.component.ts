import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface ValidationResult {
  success: boolean;
  title: string;
  message: string;
}

@Component({
  selector: 'app-validation-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './validation-modal.component.html',
  styleUrls: ['./validation-modal.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ValidationModalComponent {
  
  @Input() result: ValidationResult | null = null;
  @Output() close = new EventEmitter<void>();

  onClose(): void {
    this.close.emit();
  }
}