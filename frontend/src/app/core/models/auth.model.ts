export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAtUtc: string;
  userId: number;
  username: string;
  displayName: string;
  role: string;
}

export interface AuthSession {
  token: string;
  expiresAtUtc: string;
  userId: number;
  username: string;
  displayName: string;
  role: string;
}
