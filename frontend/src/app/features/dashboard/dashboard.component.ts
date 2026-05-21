import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { AuthService } from '../../core/services/auth.service';
import { ProductionApiService } from '../../core/services/production-api.service';
import { DashboardSummary } from '../../core/models/production.model';

@Component({
  selector: 'app-dashboard',
  imports: [MatCardModule, MatProgressBarModule, MatTableModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit, OnDestroy {
  private readonly api = inject(ProductionApiService);
  private readonly auth = inject(AuthService);
  private intervalId?: number;

  protected readonly summary = signal<DashboardSummary | null>(null);
  protected readonly displayedColumns = ['stationName', 'windowsInStation'];

  ngOnInit(): void {
    this.load();
    this.intervalId = window.setInterval(() => this.load(), 10000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  private load(): void {
    if (!this.auth.isAuthenticated()) {
      return;
    }
    this.api.getDashboard().subscribe({
      next: (res) => this.summary.set(res.data),
      error: () => {}
    });
  }
}
