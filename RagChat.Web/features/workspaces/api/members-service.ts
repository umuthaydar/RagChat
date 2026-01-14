import axiosInstance from '@/lib/axios';
import { WorkspaceMemberDto, Result, PaginatedResult } from '@/types/api-types';
import { WorkspaceRole } from '@/types/enums';

export const membersService = {
    getAll: async (workspaceId: string, pageNumber = 1, pageSize = 20): Promise<PaginatedResult<WorkspaceMemberDto>> => {
        const response = await axiosInstance.get<PaginatedResult<WorkspaceMemberDto>>(
            `/workspaces/${workspaceId}/members`, {
                params: { pageNumber, pageSize }
            }
        );
        return response.data;
    },

    add: async (workspaceId: string, userId: string, role: WorkspaceRole = WorkspaceRole.Member): Promise<Result<void>> => {
        const response = await axiosInstance.post<Result<void>>(
            `/workspaces/${workspaceId}/members`,
            {
                workspaceId, 
                userId,
                role
            }
        );
        return response.data;
    },

    updateRole: async (workspaceId: string, userId: string, newRole: WorkspaceRole): Promise<Result<void>> => {
        const response = await axiosInstance.put<Result<void>>(
            `/workspaces/${workspaceId}/members/${userId}`,
            {
                role: newRole 
            }
        );
        return response.data;
    },

    remove: async (workspaceId: string, userId: string): Promise<Result<void>> => {
        const response = await axiosInstance.delete<Result<void>>(
            `/workspaces/${workspaceId}/members/${userId}`
        );
        return response.data;
    }
};