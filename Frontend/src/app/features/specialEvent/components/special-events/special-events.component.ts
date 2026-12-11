import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SpecialEventListComponent } from '../special-event-list/special-event-list.component';
import { CreateSpecialEventComponent } from '../create-special-event/create-special-event.component';
import { SpecialEventDetailsComponent } from '../special-event-details/special-event-details.component';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';

@Component({
  selector: 'app-special-events',
  standalone: true,
  imports: [
    CommonModule,
    SpecialEventListComponent,
    CreateSpecialEventComponent,
    SpecialEventDetailsComponent,
    HasRoleDirective
  ],
  templateUrl: './special-events.component.html'
})
export class SpecialEventsComponent {
  isCreating = signal(false);
  isViewingDetails = signal(false);
  selectedEventId = signal<string | null>(null);

  onCreate(): void {
    this.isCreating.set(true);
    this.isViewingDetails.set(false);
    this.selectedEventId.set(null);
  }

  onCancel(): void {
    this.isCreating.set(false);
    this.isViewingDetails.set(false);
    this.selectedEventId.set(null);
  }

  onViewEvent(eventId: string): void {
    this.isCreating.set(false);

    this.isViewingDetails.set(false);

    queueMicrotask(() => {
      this.selectedEventId.set(eventId);
      this.isViewingDetails.set(true);
    });
  }


  onBackToList(): void {
    this.isViewingDetails.set(false);
    this.selectedEventId.set(null);
  }
}
