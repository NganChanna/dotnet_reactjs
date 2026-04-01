import { Navigate, type RouteObject } from 'react-router-dom'
import { LoginPage } from '@/features/auth/pages/LoginPage'
import { ProtectedRoute } from './ProtectedRoute'
import { AuthLayout, MainLayout } from './layouts'

export const routeConfig: RouteObject[] = [
  {
    path: '/',
    element: <MainLayout />,
    children: [
      { index: true, element: <h1>Welcome to Dashboard</h1> },
      { path: 'profile', element: <h1>Profile Page</h1> },
      { path: 'products', element: <h1>Products Page</h1> },
    ],
  },
  {
    path: '/auth',
    element: <AuthLayout />,
    children: [
      { index: true, element: <Navigate to="login" replace /> },
      { path: 'login', element: <LoginPage /> },
      { path: 'register', element: <h1>Register Page</h1> },
    ],
  },
  {
    path: '/login',
    element: <Navigate to="/auth/login" replace />,
  },
  {
    path: '/admin',
    element: (
      <ProtectedRoute requiredRole="ADMIN">
        <MainLayout />
      </ProtectedRoute>
    ),
    children: [{ index: true, element: <h1>Admin Dashboard</h1> }],
  },
  {
    path: '/unauthorized',
    element: <h1>Unauthorized</h1>,
  },
]
