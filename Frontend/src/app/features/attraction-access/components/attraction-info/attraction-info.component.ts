import { Component, Input, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AttractionDetails } from '../../models/access-control.model';

@Component({
  selector: 'app-aforo-display',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './attraction-info.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AttractionInfoComponent {
  @Input() details: AttractionDetails | null = null;

  get percentage(): number {
    if (!this.details || this.details.capacity === 0) return 0;
    return (this.details.visitorCount / this.details.capacity) * 100;
  }

  get isFull(): boolean {
    if (!this.details) return false;
    return this.details.visitorCount >= this.details.capacity;
  }

  get aforoClass(): string {
    if (this.percentage < 75) return 'bg-success';
    if (this.percentage < 100) return 'bg-warning';
    return 'bg-danger';
  }
}