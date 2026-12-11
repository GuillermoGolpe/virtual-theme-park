import { Component, signal } from '@angular/core';
import { CreateRewardComponent } from '../create-reward/create-reward.component';
import { RewardsListComponent } from '../rewards-list/rewards-list.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-rewards',
  standalone: true,
  imports: [CommonModule, RewardsListComponent, CreateRewardComponent],
  templateUrl: './rewards.component.html',
  styleUrl: './rewards.component.css'
})
export class RewardsComponent {
  isCreating = signal(false);

  onCreate(): void {
    this.isCreating.set(true);
  }

  onCancel(): void {
    this.isCreating.set(false);
  }
}
