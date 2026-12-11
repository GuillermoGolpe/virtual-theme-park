import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { HasRoleDirective } from '../../../../shared/directives/has-role.directive';
import { DailyRankingResponse } from '../../models/ranking.model';
import { RankingService } from '../../services/ranking.service';

@Component({
  selector: 'app-user-rankings',
  standalone: true,
  imports: [CommonModule, HasRoleDirective],
  templateUrl: './user-rankings.component.html',
  styleUrl: './user-rankings.component.css'
})
export class UserRankingsComponent implements OnInit {
  rankingService = inject(RankingService);
  ranking$: Observable<DailyRankingResponse[]> | null = null;

  loading = signal(true);
  error = signal<string | null>(null);

  constructor() { }

  ngOnInit(): void {
    this.loadRanking();
  }

  loadRanking(): void {
    this.loading.set(true);
    this.error.set(null);
    this.ranking$ = this.rankingService.getRankings();

    this.ranking$.subscribe({
      next: () => this.loading.set(false),
      error: (err) => {
        this.error.set('Error al cargar el ranking.');
        this.loading.set(false);
        console.error(err);
      }
    });
  }
}
