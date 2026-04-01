import { Navigate, Outlet } from 'react-router-dom'
import { useAuthStore } from '@/store/authStore'
import type { ReactNode } from 'react'

type ProtectedRouteProps = {
  children: ReactNode
  redirectTo?: string
  requiredRole?: 'USER' | 'ADMIN'
}

export const ProtectedRoute = ({
  children,
  redirectTo = '/auth/login',
  requiredRole,
}: ProtectedRouteProps) => {
  const { isAuthenticated, user } = useAuthStore()

  if (!isAuthenticated) return <Navigate to={redirectTo} replace />

  if (requiredRole && user?.role !== requiredRole) {
    return <Navigate to="/unauthorized" replace />
  }

  return children ? <>{children}</> : <Outlet />
}
