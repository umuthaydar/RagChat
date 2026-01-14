import axiosInstance from '@/lib/axios';
import { DocumentDto, PaginatedResult, Result } from '@/types/api-types';

interface PaginationParams {
    pageNumber?: number;
    pageSize?: number;
    searchText?: string;
}

const BASE_URL = '/documents';

export const documentService = {
    upload: async (file: File, workspaceId: string): Promise<Result<DocumentDto>> => {
        const formData = new FormData();
        formData.append('File', file);
        formData.append('WorkspaceId', workspaceId);

        const response = await axiosInstance.post<Result<DocumentDto>>(BASE_URL, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return response.data;
    },

    getAll: async (workspaceId: string, pagination?: PaginationParams): Promise<PaginatedResult<DocumentDto>> => {
        const params = {
            pageNumber: pagination?.pageNumber || 1,
            pageSize: pagination?.pageSize || 50,
            searchText: pagination?.searchText
        };
        
        const response = await axiosInstance.get<PaginatedResult<DocumentDto>>(`${BASE_URL}/workspace/${workspaceId}`, { params });
        return response.data;
    },

    getById: async (id: string): Promise<DocumentDto> => {
        const response = await axiosInstance.get<DocumentDto>(`${BASE_URL}/${id}`);
        return response.data;
    },

    delete: async (id: string): Promise<Result<void>> => {
        const response = await axiosInstance.delete<Result<void>>(`${BASE_URL}/${id}`);
        return response.data;
    }
};