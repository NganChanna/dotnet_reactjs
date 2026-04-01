import { useEffect } from 'react'
import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowRight, LoaderCircle, LockKeyhole, Mail } from 'lucide-react'
import { useForm } from 'react-hook-form'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { z } from 'zod'

import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form'
import { Input } from '@/components/ui/input'
import { useLogin } from '@/hooks/auth'
import { useAuthStore } from '@/store/authStore'

const loginSchema = z.object({
  email: z.email('Enter a valid email address'),
  password: z
    .string()
    .min(1, 'Password is required')
    .min(6, 'Password must be at least 6 characters'),
})

type LoginFormValues = z.infer<typeof loginSchema>

const defaultValues: LoginFormValues = {
  email: '',
  password: '',
}

export const LoginPage = () => {
  const navigate = useNavigate()
  const loginMutation = useLogin()
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const storeError = useAuthStore((state) => state.error)
  const clearError = useAuthStore((state) => state.clearError)

  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues,
  })

  useEffect(() => {
    clearError()
  }, [clearError])

  if (isAuthenticated) {
    return <Navigate to="/" replace />
  }

  const resetErrors = () => {
    clearError()
    form.clearErrors('root')
  }

  const onSubmit = async (values: LoginFormValues) => {
    resetErrors()

    try {
      await loginMutation.mutateAsync(values)
      navigate('/', { replace: true })
    } catch (error) {
      form.setError('root', {
        message:
          error instanceof Error
            ? error.message
            : 'Unable to sign in with those credentials.',
      })
    }
  }

  const rootError = form.formState.errors.root?.message ?? storeError

  return (
    <div className="space-y-4">
      <div className="space-y-2 text-center">
        <p className="text-xs font-semibold uppercase tracking-[0.28em] text-muted-foreground">
          Sample Login
        </p>
        <h1 className="font-heading text-3xl font-semibold tracking-tight">
          Sign in to your API client
        </h1>
        <p className="text-sm text-muted-foreground">
          Connect this React app to your ASP.NET auth endpoints and test the
          persisted session flow.
        </p>
      </div>

      <Card className="border border-border/70 bg-card/95 shadow-xl shadow-black/5 backdrop-blur">
        <CardHeader>
          <CardTitle>Welcome back</CardTitle>
          <CardDescription>
            Enter the account credentials exposed by your backend.
          </CardDescription>
        </CardHeader>

        <CardContent>
          <Form {...form}>
            <form
              onSubmit={form.handleSubmit(onSubmit)}
              className="space-y-5"
              noValidate
            >
              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="gap-2">
                      <Mail className="size-4 text-muted-foreground" />
                      Email
                    </FormLabel>
                    <FormControl>
                      <Input
                        {...field}
                        type="email"
                        autoComplete="email"
                        placeholder="admin@example.com"
                        onChange={(event) => {
                          resetErrors()
                          field.onChange(event)
                        }}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="password"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="gap-2">
                      <LockKeyhole className="size-4 text-muted-foreground" />
                      Password
                    </FormLabel>
                    <FormControl>
                      <Input
                        {...field}
                        type="password"
                        autoComplete="current-password"
                        placeholder="Enter your password"
                        onChange={(event) => {
                          resetErrors()
                          field.onChange(event)
                        }}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              {rootError ? (
                <div className="rounded-lg border border-destructive/20 bg-destructive/5 px-3 py-2 text-sm text-destructive">
                  {rootError}
                </div>
              ) : null}

              <Button
                type="submit"
                className="w-full"
                size="lg"
                disabled={loginMutation.isPending}
              >
                {loginMutation.isPending ? (
                  <>
                    <LoaderCircle className="size-4 animate-spin" />
                    Signing in
                  </>
                ) : (
                  <>
                    Sign in
                    <ArrowRight className="size-4" />
                  </>
                )}
              </Button>
            </form>
          </Form>
        </CardContent>

        <CardFooter className="justify-between gap-3 text-sm text-muted-foreground max-sm:flex-col max-sm:items-start">
          <span>Need an account to test registration?</span>
          <Button asChild variant="ghost" size="sm">
            <Link to="/auth/register">Open register route</Link>
          </Button>
        </CardFooter>
      </Card>
    </div>
  )
}
