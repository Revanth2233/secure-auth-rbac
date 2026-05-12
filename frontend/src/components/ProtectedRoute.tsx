import { Navigate } from '@tanstack/react-router';
import { useAuthStore } from '../store/authStore';

interface Props {
  children: React.ReactNode;
  requiredRole?: string;
  requiredPermission?: { resource: string; action: string };
}

export const ProtectedRoute = ({ children, requiredRole, requiredPermission }: Props) => {
  const { isAuthenticated, hasRole, hasPermission } = useAuthStore();

  if (!isAuthenticated) return <Navigate to="/login" />;
  if (requiredRole && !hasRole(requiredRole)) return <Navigate to="/unauthorized" />;
  if (requiredPermission && !hasPermission(requiredPermission.resource, requiredPermission.action))
    return <Navigate to="/unauthorized" />;

  return <>{children}</>;
};
