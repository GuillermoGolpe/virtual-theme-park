export interface LoginRequest {
  email?: string | null;
  password?: string | null;
}

export interface TokenResponse {
  token?: string | null;
}

export interface CreateUserRequest {
  name?: string | null;
  lastName?: string | null;
  email?: string | null;
  password?: string | null;
  dateOfBirth: string;
}

export interface SignupResponse {
  isAdmin: boolean;
}
