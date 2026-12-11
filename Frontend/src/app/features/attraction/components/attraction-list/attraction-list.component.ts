import { Component, inject, EventEmitter, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AttractionService } from '../../../../core/services/attraction.service';
import { AttractionResponse } from '../../../../core/models/attraction.model';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { Observable } from 'rxjs';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-attraction-list',
  standalone: true,
  imports: [
    CommonModule, 
    HasRoleDirective, 
    NgbAccordionModule, 
    RouterModule
  ],
  templateUrl: './attraction-list.component.html',
  styleUrls: ['./attraction-list.component.css']
})
export class AttractionListComponent implements OnInit {
  attractionService = inject(AttractionService);

  attractions$: Observable<AttractionResponse[]> | null = null;

  constructor() { }

  @Output() editAttraction = new EventEmitter<AttractionResponse>();
  @Output() createAttraction = new EventEmitter<void>();

  create(): void {
    this.createAttraction.emit();
  }

  ngOnInit(): void {
    this.attractions$ = this.attractionService.getAll();
    this.attractions$.subscribe({
      error: (err) => console.log(err),
    });
  }

  reload(): void {
    this.attractions$ = this.attractionService.getAll();
  }

  edit(a: AttractionResponse): void {
    this.editAttraction.emit(a);
  }

  delete(a: AttractionResponse): void {
    if (!confirm(`¿Eliminar "${a.name}"?`)) return;
    this.attractionService.delete(a.id).subscribe({
      next: () => this.reload(),
    });
  }

  trackById(_i: number, a: AttractionResponse) { return a.id; }
}