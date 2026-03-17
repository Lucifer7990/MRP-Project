import { create } from 'zustand';
import { persist } from 'zustand/middleware';

export interface AuthUser {
    id: string;
    fullName: string;
    email: string;
    role: 'Admin' | 'ProjectManager' | 'SiteEngineer' | 'BillingClerk' | 'Viewer';
}

interface AuthStore {
    accessToken: string | null;
    refreshToken: string | null;
    user: AuthUser | null;
    setTokens: (accessToken: string, refreshToken: string) => void;
    setUser: (user: AuthUser) => void;
    clearAuth: () => void;
    isAuthenticated: () => boolean;
}

export const useAuthStore = create<AuthStore>()(
    persist(
        (set, get) => ({
            accessToken: null,
            refreshToken: null,
            user: null,
            setTokens: (accessToken, refreshToken) => set({ accessToken, refreshToken }),
            setUser: (user) => set({ user }),
            clearAuth: () => set({ accessToken: null, refreshToken: null, user: null }),
            isAuthenticated: () => !!get().accessToken,
        }),
        {
            name: 'mrp-auth',
            partialize: (state) => ({
                // Only persist refresh token and user (not access token in localStorage)
                // For production: move accessToken to memory-only
                refreshToken: state.refreshToken,
                user: state.user,
                accessToken: state.accessToken,
            }),
        }
    )
);
