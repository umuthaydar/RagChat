import { create } from 'zustand';
import { persist, createJSONStorage } from 'zustand/middleware';
import { useShallow } from 'zustand/react/shallow';
import { UserDto, WorkspaceDto } from '@/types/api-types';
import { jwtDecode } from "jwt-decode";

interface CustomJwtPayload {
  sub: string;
  email: string;
  role: string | string[];
  exp: number;
}

interface AuthState {
  user: UserDto | null;
  accessToken: string | null;
  refreshToken: string | null;

  userSystemRole: string | null;

  workspaces: WorkspaceDto[];
  activeWorkspace: WorkspaceDto | null;
  isAuthenticated: boolean;

  setAuth: (user: UserDto, accessToken: string, refreshToken: string) => void;
  setTokens: (accessToken: string, refreshToken: string) => void;
  setWorkspaces: (workspaces: WorkspaceDto[]) => void;
  setActiveWorkspace: (workspace: WorkspaceDto | null) => void;
  setUser: (user: UserDto) => void;
  logout: () => void;
  updateUser: (user: Partial<UserDto>) => void;
}

const extractRoleFromToken = (token: string): string | null => {
  try {
    const decoded = jwtDecode<CustomJwtPayload>(token);

    const roleClaim = decoded.role;

    if (!roleClaim) return null;

    if (Array.isArray(roleClaim)) {
      return roleClaim.includes("SystemAdmin") ? "SystemAdmin" : roleClaim[0];
    }

    return roleClaim;
  } catch (error) {
    console.error("Token decode hatası:", error);
    return null;
  }
};

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      user: null,
      accessToken: null,
      refreshToken: null,
      userSystemRole: null,
      workspaces: [],
      activeWorkspace: null,
      isAuthenticated: false,

      setAuth: (user, accessToken, refreshToken) => {
        const role = extractRoleFromToken(accessToken);
        set({
          user,
          accessToken,
          refreshToken,
          userSystemRole: role,
          isAuthenticated: true
        });
      },

      setTokens: (accessToken, refreshToken) => {
        const role = extractRoleFromToken(accessToken);
        set({
          accessToken,
          refreshToken,
          userSystemRole: role
        });
      },

      setWorkspaces: (workspaces) => set({ workspaces }),
      setActiveWorkspace: (activeWorkspace) => set({ activeWorkspace }),
      setUser: (user) => set({ user }),

      logout: () => {
        set({
          user: null,
          accessToken: null,
          refreshToken: null,
          userSystemRole: null,
          workspaces: [],
          activeWorkspace: null,
          isAuthenticated: false
        });
        localStorage.removeItem('auth-storage');
      },

      updateUser: (updatedUser) => set((state) => ({
        user: state.user ? { ...state.user, ...updatedUser } : null
      })),
    }),
    {
      name: 'auth-storage',
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        accessToken: state.accessToken,
        refreshToken: state.refreshToken,
        activeWorkspace: state.activeWorkspace,
        user: state.user,
        userSystemRole: state.userSystemRole,
        isAuthenticated: state.isAuthenticated
      }),
    }
  )
);

export const useUser = () => useAuthStore((state) => state.user);
export const useAccessToken = () => useAuthStore((state) => state.accessToken);
export const useActiveWorkspace = () => useAuthStore((state) => state.activeWorkspace);
export const useIsAuthenticated = () => useAuthStore((state) => state.isAuthenticated);
export const useUserSystemRole = () => useAuthStore((state) => state.userSystemRole);

export const useAuthActions = () => useAuthStore(
  useShallow((state) => ({
    setAuth: state.setAuth,
    setTokens: state.setTokens,
    logout: state.logout,
    setActiveWorkspace: state.setActiveWorkspace,
    setWorkspaces: state.setWorkspaces,
    setUser: state.setUser,
    updateUser: state.updateUser
  }))
);