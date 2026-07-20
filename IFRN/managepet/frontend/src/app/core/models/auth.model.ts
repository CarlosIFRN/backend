export interface LoginRequest {
  usuario: string;
  senha: string;
}

export interface UsuarioLogado {
  nomeUsuario: string;
  email: string;
  role: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  usuario: UsuarioLogado;
}
