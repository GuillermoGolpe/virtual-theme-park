import { Component, signal } from '@angular/core';
import { AttractionListComponent } from '../../components/attraction-list/attraction-list.component';
import { ModifyAttractionComponent } from '../../components/modify-attraction/modify-attraction.component';
import { CreateAttractionComponent } from '../create-attraction/create-attraction.component';
import { AttractionResponse } from '../../../../core/models/attraction.model';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-attractions',
  standalone: true,
  imports: [CommonModule,
     AttractionListComponent, 
     ModifyAttractionComponent, 
     CreateAttractionComponent],
  templateUrl: './attractions.component.html',
})
export class AttractionsComponent {
  selectedAttraction = signal<AttractionResponse | null>(null);
  isCreating = signal(false);


  onEdit(attraction: AttractionResponse): void {
    this.selectedAttraction.set(attraction);
    this.isCreating.set(false);
  }

  onCancel(): void {
    this.selectedAttraction.set(null);
    this.isCreating.set(false);
  }

  onCreate(): void {
    this.selectedAttraction.set(null);
    this.isCreating.set(true);
  }
}

