/**
 * * Api Endpoints
 */

export const API_ENDPOINT = {
  AUTH: {
    LOGIN: '/Auth/login',
    REGISTER: '/Auth/register',
    REFRESH: '/Auth/refresh-token',
    LOGOUT: '/Auth/logout',
    GET_USER: '/Auth/me',
  },
} as const
