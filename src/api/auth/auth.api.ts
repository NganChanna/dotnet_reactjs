import { API_ENDPOINT } from '../api'
import { apiClient } from '../client'
import {
  type User,
  type AuthResponse,
  type LoginCredential,
  type RegisterData,
} from '../types/auth'

export const authApi = {
  login: (credentials: LoginCredential) =>
    apiClient.post<AuthResponse>(API_ENDPOINT.AUTH.LOGIN, credentials),

  register: (data: RegisterData) =>
    apiClient.post<AuthResponse>(API_ENDPOINT.AUTH.REGISTER, data),

  refreshToken: (refreshToken: string) =>
    apiClient.post<AuthResponse>(API_ENDPOINT.AUTH.REFRESH, { refreshToken }),

  logout: () => apiClient.post(API_ENDPOINT.AUTH.LOGOUT),

  getCurrentUser: () => apiClient.get<User>(API_ENDPOINT.AUTH.GET_USER),
}
