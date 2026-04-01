import { authApi } from '@/api/auth/auth.api'
import { useAuthStore } from '@/store/authStore'
import { useMutation, useQueryClient } from '@tanstack/react-query'

export const useLogin = () => {
  const queryClient = useQueryClient()

  const { clearError, setUser, setTokens, setError } = useAuthStore()

  return useMutation({
    mutationFn: authApi.login,
    onMutate: () => {
      clearError()
    },
    onSuccess: (data) => {
      setTokens(data.accessToken, data.refreshToken)
      setUser(data.user)
      clearError()

      queryClient.invalidateQueries({ queryKey: ['user'] })
    },
    onError: (error) => {
      setError(error.message || 'Login failed!')
    },
  })
}
