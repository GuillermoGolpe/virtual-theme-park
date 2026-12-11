import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, OnInit, Output, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { RewardResponse } from '../../models/rewards.model';
import { RewardsService } from '../../services/rewards.service';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { ProfileService } from '../../../profile/services/profile.service';

@Component({
  selector: 'app-rewards-list',
  standalone: true,
  imports: [CommonModule, HasRoleDirective, NgbAccordionModule],
  templateUrl: './rewards-list.component.html',
  styleUrl: './rewards-list.component.css'
})
export class RewardsListComponent implements OnInit {
  rewardService = inject(RewardsService);
  profileService = inject(ProfileService);

  rewards$: Observable<RewardResponse[]> | null = null;

  userPoints = signal(0);
  userLevel = signal<string | null>("None");

  @Output() createReward = new EventEmitter<void>();

  constructor() { }

  ngOnInit(): void {
    this.loadRewards();
    this.loadUserProfile();
  }

  loadRewards(): void {
    this.rewards$ = this.rewardService.getRewards().pipe(
      tap({
        error: (err) => console.error('Error loading rewards:', err)
      })
    );
  }

  loadUserProfile(): void {
    this.profileService.getCurrentUser().subscribe(profile => {
      if (profile.visitorProfile === null) return;
      this.userPoints.set(profile.visitorProfile.totalPoints);
      this.userLevel.set(profile.visitorProfile.membership);
    });
  }

  create(): void {
    this.createReward.emit();
  }

  redeem(r: RewardResponse): void {
    this.rewardService.redeem(r.id).subscribe({
      next: () => {
        this.loadRewards();
        this.loadUserProfile();
      },
      error: (err) => {
        console.error('Failed to redeem reward:', err);
      }
    });
  }

  visitorCanPurchaseReward(reward: RewardResponse): boolean {
    return reward.stock !== 0 &&
      this.userPoints() >= reward.price &&
      this.userLevel() === reward.requiredLevel;
  }

  translateRequiredLevel(level: string | null): string {
    if (level === null)
      return "Ninguno";

    switch (level) {
      case "Standard":
        return "Estandar";
      case "Premium":
        return "Premium";
      case "VIP":
        return "VIP";
    }
    return "Invalido";
  }
}
