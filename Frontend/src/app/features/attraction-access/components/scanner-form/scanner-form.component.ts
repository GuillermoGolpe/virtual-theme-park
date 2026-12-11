import { Component, Output, EventEmitter, inject, ChangeDetectionStrategy, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

export type TokenType = 'QR' | 'NFC';

export interface ScanRequest {
  token: string;
  tokenType: TokenType;
}

@Component({
  selector: 'app-scanner-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './scanner-form.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ScannerFormComponent {
  @Input() isLoading: boolean | null = false;
  @Input() attractionSelected: boolean = false;
  @Output() validateToken = new EventEmitter<ScanRequest>();

  private fb = inject(FormBuilder);
  public scannerForm: FormGroup;

  constructor() {
    this.scannerForm = this.fb.group({
      token: ['', [Validators.required, Validators.minLength(36), Validators.maxLength(36)]],
      tokenType: ['QR', [Validators.required]]
    });
  }

  onSubmit(): void {
    if (this.scannerForm.invalid) {
      this.scannerForm.markAllAsTouched();
      return;
    }
    this.validateToken.emit(this.scannerForm.value);
    this.scannerForm.get('token')?.reset();
  }
}