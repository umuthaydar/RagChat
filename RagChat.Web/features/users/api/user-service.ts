import axiosInstance from '@/lib/axios';
import { UserDto, Result, PaginatedResult } from '@/types/api-types';

export interface UpdateProfileRequest {
    userId: string;
    firstName: string;
    lastName: string;
    role: string;
}

export interface ChangePasswordRequest {
    currentPassword: string;
    newPassword: string;
    confirmNewPassword: string;
}

export interface CreateUserRequest {
    email: string;
    firstName: string;
    lastName: string;
    password: string;
    role: string;
}

export interface AssignRoleRequest {
    role: string;
}

export interface ToggleStatusRequest {
    isActive: boolean;
}

const BASE_URL = '/users';

export const userService = {
    getAll: async (pageNumber = 1, pageSize = 50, searchTerm?: string): Promise<PaginatedResult<UserDto>> => {
        const response = await axiosInstance.get<PaginatedResult<UserDto>>(BASE_URL, {
            params: { pageNumber, pageSize, searchTerm }
        });
        return response.data;
    },

    getMe: async (): Promise<UserDto> => {
        const response = await axiosInstance.get<UserDto>(`${BASE_URL}/me`);
        return response.data;
    },

    updateProfile: async (data: UpdateProfileRequest): Promise<Result<void>> => {
        const response = await axiosInstance.put<Result<void>>(`${BASE_URL}/profile`, data);
        return response.data;
    },

    changePassword: async (data: ChangePasswordRequest): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>(`${BASE_URL}/change-password`, data);
        return response.data;
    },

    create: async (data: CreateUserRequest): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>(BASE_URL, data);
        return response.data;
    },

    assignRole: async (userId: string, role: string): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>(`${BASE_URL}/${userId}/roles`, { role });
        return response.data;
    },

    toggleStatus: async (userId: string, isActive: boolean): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>(`${BASE_URL}/${userId}/toggle-status`, { isActive });
        return response.data;
    },

    remove: async (userId: string): Promise<Result<void>> => {
        const response = await axiosInstance.delete<Result<void>>(`${BASE_URL}/${userId}`);
        return response.data;
    }
};