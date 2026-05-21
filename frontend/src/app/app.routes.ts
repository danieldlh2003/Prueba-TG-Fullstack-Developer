import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { MainLayoutComponent } from './shared/layout/main-layout.component';
import { LoginComponent } from './features/auth/login.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { ProductionListComponent } from './features/production/production-list.component';
import { ProductionDetailComponent } from './features/production/production-detail.component';
import { TraceabilityComponent } from './features/traceability/traceability.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, canActivate: [guestGuard] },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: DashboardComponent },
      { path: 'production', component: ProductionListComponent },
      { path: 'production/:id', component: ProductionDetailComponent },
      { path: 'traceability', component: TraceabilityComponent }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
