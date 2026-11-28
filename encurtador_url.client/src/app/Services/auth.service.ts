import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, switchMap, tap } from 'rxjs';
import { API_URL } from './api.config';

export interface LoginDTO {
  nameOrEmail: string;
  password: string;
}

export interface RegisterDTO {
  name: string;
  email: string;
  password: string;
}

const TOKEN_KEY = 'auth_token';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = `${API_URL}/Auth`;

  readonly isLoggedIn = signal<boolean>(!!this.getToken());

  constructor(private http: HttpClient) { }

  login(dto: LoginDTO): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.apiUrl}/Login`, dto).pipe(
      tap(res => this.setToken(res.token))
    );
  }

  // Cria a conta e já faz login em seguida
  register(dto: RegisterDTO): Observable<{ token: string }> {
    return this.http.post(`${this.apiUrl}/Register`, dto).pipe(
      switchMap(() => this.login({ nameOrEmail: dto.email, password: dto.password }))
    );
  }

  logout(): void {
    try { localStorage.removeItem(TOKEN_KEY); } catch { }
    this.isLoggedIn.set(false);
  }

  getToken(): string | null {
    try {
      const token = localStorage.getItem(TOKEN_KEY);
      // Descarta tokens salvos em formato inválido (ex.: JSON inteiro de logins antigos)
      if (token && token.split('.').length !== 3) {
        localStorage.removeItem(TOKEN_KEY);
        return null;
      }
      return token;
    } catch {
      return null;
    }
  }

  private setToken(token: string): void {
    try { localStorage.setItem(TOKEN_KEY, token); } catch { console.error('Failed to set token in localStorage'); }
    this.isLoggedIn.set(true);
  }
}
