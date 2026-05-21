import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { AuthSession, LoginRequest, LoginResponse } from '../models/auth.model';

const STORAGE_KEY = 'pt_auth_session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly sessionSignal = signal<AuthSession | null>(this.loadSession());

  readonly session = this.sessionSignal.asReadonly();
  readonly isAuthenticated = computed(() => {
    const s = this.sessionSignal();
    if (!s) return false;
    return new Date(s.expiresAtUtc) > new Date();
  });

  constructor(private readonly http: HttpClient) {}

  login(request: LoginRequest) {
    return this.http
      .post<ApiResponse<LoginResponse>>(`${environment.apiUrl}/auth/login`, request)
      .pipe(
        tap((res) => {
          if (res.success && res.data) {
            const session: AuthSession = { ...res.data };
            this.sessionSignal.set(session);
            localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
          }
        })
      );
  }

  logout(): void {
    this.sessionSignal.set(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  getToken(): string | null {
    return this.sessionSignal()?.token ?? null;
  }

  private loadSession(): AuthSession | null {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    try {
      const session = JSON.parse(raw) as AuthSession;
      return new Date(session.expiresAtUtc) > new Date() ? session : null;
    } catch {
      return null;
    }
  }
}
