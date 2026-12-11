import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-alert',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './alert.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AlertComponent {
  @Input() type: 'success' | 'danger' | 'info' = 'info';
  @Input() message: string | null = null;
  
  @Output() dismiss = new EventEmitter<void>();

  get alertClass(): string {
    return `alert alert-${this.type} alert-dismissible fade show`;
  }

  onClose(): void {
    this.dismiss.emit();
  }
}