import axiosInstance from '@/lib/axios';
import { NotificationDto, PaginatedResult, Result } from '@/types/api-types';

interface PaginationParams {
    pageNumber?: number;
    pageSize?: number;
}

const NOTIFICATIONS_BASE = '/notifications';

export const notificationService = {
    getNotifications: async (pagination?: PaginationParams): Promise<PaginatedResult<NotificationDto>> => {
        const params = {
            pageNumber: pagination?.pageNumber || 1,
            pageSize: pagination?.pageSize || 10,
        };
        const response = await axiosInstance.get<PaginatedResult<NotificationDto>>(NOTIFICATIONS_BASE, {
            params
        });
        return response.data;
    },

    markAsRead: async (id: string): Promise<Result<void>> => {
        const response = await axiosInstance.put<Result<void>>(`${NOTIFICATIONS_BASE}/${id}/read`);
        return response.data;
    },

    markAllAsRead: async (): Promise<Result<void>> => {
        const response = await axiosInstance.put<Result<void>>(`${NOTIFICATIONS_BASE}/read-all`);
        return response.data;
    }
};
