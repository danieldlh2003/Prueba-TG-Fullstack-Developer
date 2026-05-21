import { Injectable, signal } from '@angular/core';

export interface AppNotification {
  type: 'error' | 'success' | 'info';
  message: string;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  readonly notification = signal<AppNotification | null>(null);

  error(message: string): void {
    this.notification.set({ type: 'error', message });
  }

  success(message: string): void {
    this.notification.set({ type: 'success', message });
  }

  clear(): void {
    this.notification.set(null);
  }
}
