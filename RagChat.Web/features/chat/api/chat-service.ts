import axiosInstance from '@/lib/axios';
import { PaginatedResult, ChatSessionDto, ChatMessageDto } from '@/types/api-types';

interface PaginationParams {
    pageNumber?: number;
    pageSize?: number;
}

export interface CreateSessionRequest {
    workspaceId: string;
    title?: string;
}

export interface SendMessageRequest {
    sessionId: string;
    message: string;
}

export interface RenameSessionRequest {
    sessionId: string;
    title: string;
}

const BASE_URL = '/chats';

export const chatService = {
    createSession: async (data: CreateSessionRequest): Promise<string> => {
        const response = await axiosInstance.post<string>(BASE_URL, data);
        return response.data;
    },

    sendMessage: async (data: SendMessageRequest): Promise<void> => {
        await axiosInstance.post<void>(`${BASE_URL}/${data.sessionId}/messages`, { 
            message: data.message 
        });
    },

    getWorkspaceSessions: async (workspaceId: string, pagination?: PaginationParams): Promise<PaginatedResult<ChatSessionDto>> => {
        const params = {
            pageNumber: pagination?.pageNumber || 1,
            pageSize: pagination?.pageSize || 50,
        };
        const response = await axiosInstance.get<PaginatedResult<ChatSessionDto>>(`${BASE_URL}/workspace/${workspaceId}`, { params });
        return response.data;
    },

    getSessionMessages: async (sessionId: string, pagination?: PaginationParams): Promise<PaginatedResult<ChatMessageDto>> => {
        const params = {
            pageNumber: pagination?.pageNumber || 1,
            pageSize: pagination?.pageSize || 100,
        };
        const response = await axiosInstance.get<PaginatedResult<ChatMessageDto>>(`${BASE_URL}/${sessionId}/messages`, { params });
        return response.data;
    },

    renameSession: async (data: RenameSessionRequest): Promise<void> => {
        await axiosInstance.put<void>(`${BASE_URL}/${data.sessionId}/rename`, {
            sessionId: data.sessionId,
            newTitle: data.title
        });
    },

    deleteSession: async (sessionId: string): Promise<void> => {
        await axiosInstance.delete<void>(`${BASE_URL}/${sessionId}`);
    }
};