import axiosInstance from '@/lib/axios';
import { PaginatedResult, WorkspaceDto, Result } from '@/types/api-types';

const BASE_URL = '/workspaces';

export interface CreateWorkspaceRequest {
    name: string;
    description?: string;
}

export interface UpdateWorkspaceRequest {
    id: string;
    name: string;
    description?: string;
}

export const workspaceService = {
    getAll: async (pageNumber = 1, pageSize = 50, searchText?: string): Promise<PaginatedResult<WorkspaceDto>> => {
        const response = await axiosInstance.get<PaginatedResult<WorkspaceDto>>(BASE_URL, {
            params: { pageNumber, pageSize, searchText }
        });
        return response.data;
    },

    getById: async (id: string): Promise<WorkspaceDto> => {
        const response = await axiosInstance.get<WorkspaceDto>(`${BASE_URL}/${id}`);
        return response.data;
    },

    create: async (data: CreateWorkspaceRequest): Promise<Result<string>> => {
        const response = await axiosInstance.post<Result<string>>(BASE_URL, data);
        return response.data;
    },

    update: async (data: UpdateWorkspaceRequest): Promise<Result<void>> => {
        const response = await axiosInstance.put<Result<void>>(`${BASE_URL}/${data.id}`, data);
        return response.data;
    },

    delete: async (id: string): Promise<Result<void>> => {
        const response = await axiosInstance.delete<Result<void>>(`${BASE_URL}/${id}`);
        return response.data;
    }
};