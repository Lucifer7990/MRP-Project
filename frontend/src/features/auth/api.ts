import { useMutation } from '@tanstack/react-query';
import { apiClient } from '@/lib/axiosClient';
import { useAuthStore } from '@/store/authStore';
import type { LoginRequest, LoginResponse } from './types';

export function useLogin() {
    return useMutation({
        mutationFn: async (data: LoginRequest) => {
            const res = await apiClient.post<{ data: LoginResponse }>('/api/v1/auth/login', data);
            return res.data.data;
        },
        onSuccess: (data) => {
            useAuthStore.getState().setTokens(data.accessToken, data.refreshToken);
            useAuthStore.getState().setUser({
                id: data.user.id,
                fullName: data.user.fullName,
                email: data.user.email,
                role: data.user.role,
            });
        },
    });
}
