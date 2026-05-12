import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useAuthStore } from '../store/authStore';
import { authApi } from '../services/authApi';

export const useLogin = () => {
  const setAuth = useAuthStore(s => s.setAuth);
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: authApi.login,
    onSuccess: data => {
      setAuth(data.user, data.accessToken);
      // Store refresh token in httpOnly-like session (use secure storage in prod)
      sessionStorage.setItem('refreshToken', data.refreshToken);
      queryClient.clear();
    },
  });
};

export const useLogout = () => {
  const clearAuth = useAuthStore(s => s.clearAuth);
  const queryClient = useQueryClient();

  return () => {
    sessionStorage.removeItem('refreshToken');
    clearAuth();
    queryClient.clear();
  };
};

export const usePermission = (resource: string, action: string) =>
  useAuthStore(s => s.hasPermission(resource, action));

export const useRole = (role: string) =>
  useAuthStore(s => s.hasRole(role));
