export type LoginCredential = {
  email: string
  password: string
}

export type RegisterData = {
  firstName?: string
  lastName?: string
  email: string
  password: string
  confirmPassword?: string
}

export type AuthResponse = {
  accessToken: string
  refreshToken?: string
  user: User
}

export type User = {
  id: string
  firstName: string
  lastName: string
  email: string
  imageUrl?: string
  role: 'USER' | 'ADMIN'
  creeatedAt?: string
}
