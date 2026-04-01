import { create } from 'zustand'
import { persist, createJSONStorage } from 'zustand/middleware'
import { type User, type AuthResponse } from '@/api/types/auth'

type AuthState = {
  /// Data
  user: User | null
  accessToken: string | null
  refreshToken: string | null
  isAuthenticated: boolean
  isLoading: boolean
  error: string | null

  // Action
  setUser: (user: User) => void
  setTokens: (accessToken: string, refreshToken?: string) => void
  setLoading: (isLoading: boolean) => void
  setError: (isError: string | null) => void

  login: (data: AuthResponse) => void
  logout: () => void
  clearError: () => void
  updateUser: (updates: Partial<User>) => void
}

// Create the store
export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      user: null,
      accessToken: null,
      refreshToken: null,
      isAuthenticated: false,
      isLoading: false,
      error: null,

      setUser: (user) =>
        set({
          user,
          isAuthenticated: !!user,
        }),

      setTokens: (accessToken, refreshToken) =>
        set({
          accessToken,
          refreshToken: refreshToken || null,
        }),

      setLoading: (isLoading) =>
        set({
          isLoading,
        }),

      setError: (error) => set({ error }),

      login: (data: AuthResponse) =>
        set({
          user: data.user,
          accessToken: data.accessToken,
          refreshToken: data.refreshToken ?? null,
          isAuthenticated: true,
          error: null,
        }),

      logout: () =>
        set({
          user: null,
          accessToken: null,
          refreshToken: null,
          isAuthenticated: false,
          error: null,
        }),

      clearError: () => set({ error: null }),

      updateUser: (updates) =>
        set((state) => ({
          user: state.user ? { ...state.user, ...updates } : null,
        })),
    }),
    {
      name: 'auth-storage',
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        user: state.user,
        accessToken: state.accessToken,
        refreshToken: state.refreshToken,
        isAuthenticated: state.isAuthenticated,
      }),
    },
  ),
)
