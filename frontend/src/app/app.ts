import { Component, effect, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { NotificationService } from './shared/services/notification.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, MatSnackBarModule],
  template: '<router-outlet />',
  styleUrl: './app.scss'
})
export class App {
  private readonly snackBar = inject(MatSnackBar);
  private readonly notifications = inject(NotificationService);

  constructor() {
    effect(() => {
      const n = this.notifications.notification();
      if (!n) return;
      this.snackBar.open(n.message, 'Cerrar', {
        duration: 5000,
        panelClass: [n.type === 'error' ? 'snack-error' : 'snack-success'],
        horizontalPosition: 'center',
        verticalPosition: 'bottom'
      });
      this.notifications.clear();
    });
  }
}
