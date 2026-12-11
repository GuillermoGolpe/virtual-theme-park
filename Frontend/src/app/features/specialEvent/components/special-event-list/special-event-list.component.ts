import { Component, EventEmitter, OnInit, Output, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SpecialEventService } from '../../../../core/services/special-event.service';
import { GetEventResponse } from '../../../../core/models/special-event.model';
import { Observable } from 'rxjs';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-special-event-list',
  standalone: true,
  imports: [CommonModule, NgbAccordionModule],
  templateUrl: './special-event-list.component.html',
  styleUrls: ['./special-event-list.component.css']
})
export class SpecialEventListComponent implements OnInit {

  private eventService = inject(SpecialEventService);

  @Output() createEvent = new EventEmitter<void>();
  @Output() viewEvent = new EventEmitter<string>();


  events$!: Observable<GetEventResponse[]>;

  ngOnInit(): void {
    this.events$ = this.eventService.getAll();
  }

  onCreate(): void {
    this.createEvent.emit();
  }

  deleteEvent(event: GetEventResponse): void {
    if (!confirm(`¿Eliminar el evento "${event.name}"?`)) return;

    this.eventService.delete(event.id).subscribe({
      next: () => this.events$ = this.eventService.getAll()
    });
  }

  onView(event: GetEventResponse): void {
  this.viewEvent.emit(event.id);
  }

  trackById(_i: number, item: GetEventResponse) {
    return item.id;
  }
}
