import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';

export interface Session {
  userId: string; companyId: string; email: string;
  firstName: string | null; lastName: string | null; roles: string[];
  accessToken: string; expiresAt: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly key = 'sicotyc.session';
  readonly session = signal<Session | null>(this.restore());

  token(): string | null {
    const session = this.session();
    if (!session || Date.parse(session.expiresAt) <= Date.now()) {
      this.clear();
      return null;
    }
    return session.accessToken;
  }

  login(email: string, password: string) {
    return this.http.post<Session>('/api/auth/login', { email, password }).pipe(tap(session => {
      sessionStorage.setItem(this.key, JSON.stringify(session));
      this.session.set(session);
    }));
  }

  me() {
    return this.http.get<Omit<Session, 'accessToken' | 'expiresAt'>>('/api/auth/me').pipe(tap(user => {
      const session = this.session();
      if (session) {
        const updated = { ...session, ...user };
        this.session.set(updated);
        sessionStorage.setItem(this.key, JSON.stringify(updated));
      }
    }));
  }

  clear() { sessionStorage.removeItem(this.key); this.session.set(null); }
  logout() { this.clear(); void this.router.navigateByUrl('/login'); }

  private restore(): Session | null {
    try {
      const session = JSON.parse(sessionStorage.getItem(this.key) || 'null') as Session | null;
      if (session && typeof session.accessToken === 'string' && Array.isArray(session.roles)
          && Date.parse(session.expiresAt) > Date.now()) return session;
    } catch { /* La sesión inválida requiere un nuevo acceso. */ }
    sessionStorage.removeItem(this.key);
    return null;
  }
}
