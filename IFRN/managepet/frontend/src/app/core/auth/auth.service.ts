import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, UsuarioLogado } from '../models/auth.model';

const TOKEN_KEY = 'petshop.token';
const USUARIO_KEY = 'petshop.usuario';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenSignal = signal<string | null>(sessionStorage.getItem(TOKEN_KEY));
  private readonly usuarioSignal = signal<UsuarioLogado | null>(this.lerUsuarioArmazenado());

  readonly usuario = this.usuarioSignal.asReadonly();
  readonly estaAutenticado = computed(() => !!this.tokenSignal());

  constructor(private readonly http: HttpClient) {}

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiUrl}/auth/login`, request).pipe(
      tap((response) => {
        this.tokenSignal.set(response.token);
        this.usuarioSignal.set(response.usuario);
        sessionStorage.setItem(TOKEN_KEY, response.token);
        sessionStorage.setItem(USUARIO_KEY, JSON.stringify(response.usuario));
      }),
    );
  }

  logout(): void {
    this.tokenSignal.set(null);
    this.usuarioSignal.set(null);
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(USUARIO_KEY);
  }

  getToken(): string | null {
    return this.tokenSignal();
  }

  private lerUsuarioArmazenado(): UsuarioLogado | null {
    const raw = sessionStorage.getItem(USUARIO_KEY);
    return raw ? (JSON.parse(raw) as UsuarioLogado) : null;
  }
}
