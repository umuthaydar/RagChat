import axiosInstance from '@/lib/axios';
import { Result, LoginResponse } from '@/types/api-types';

export interface LoginRequest {
    email: string;
    password?: string;
}

export interface RefreshTokenRequest {
    accessToken: string;
    refreshToken: string;
}

export interface ResetPasswordRequest {
    email: string;
    token: string;
    newPassword: string;
}

export interface RevokeTokenRequest {
    token: string;
}

export const authService = {
    login: async (credentials: LoginRequest): Promise<LoginResponse> => {
        const response = await axiosInstance.post<LoginResponse>('/auth/login', credentials);
        return response.data;
    },

    refreshToken: async (data: RefreshTokenRequest): Promise<Result<LoginResponse>> => {
        const response = await axiosInstance.post<Result<LoginResponse>>('/auth/refresh-token', data);
        return response.data;
    },

    resetPassword: async (data: ResetPasswordRequest): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>('/auth/reset-password', data);
        return response.data;
    },

    revokeToken: async (data: RevokeTokenRequest): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>('/auth/revoke-token', data);
        return response.data;
    }
};