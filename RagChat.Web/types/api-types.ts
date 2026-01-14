import { DocumentType, MessageSender, WorkspaceRole } from "./enums";

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiration: string;
  userId: string;
  email: string;
  fullName: string;
}

export interface UserDto {
  id: string;
  email: string;
  fullName: string;
}

export interface WorkspaceDto {
  id: string;
  name: string;
  description?: string | null;
  userRole: WorkspaceRole;
  createdAt: string;
}

export interface DocumentDto {
  id: string;
  workspaceId: string;
  fileName: string;
  fileType: string;
  fileSize: number;
  url?: string;
  createdAt: string;
  status: string;
  documentType: DocumentType;
  title: string;
}


export interface ChatSessionDto {
  id: string;
  title: string;
}

export interface ChatMessageDto {
  id: string;
  sessionId: string;
  content: string;
  role: MessageSender;
  sender: 'User' | 'Assistant'
  createdAt: string;
  citations?: CitationDto[];
}

export interface CitationDto {
    documentId: string;
    documentTitle: string;
    pageNumber?: number | null;
}

export interface WorkspaceMemberDto {
  userId: string;
  fullName: string;
  email: string;
  role: WorkspaceRole;
  joinedAt: string;
  avatarUrl?: string;
}

export interface UpdateMemberRoleRequest {
  userId: string;
  role: WorkspaceRole;
}

export interface Result<T> {
  data: T;
  isSuccess: boolean;
  error: any;
}

export interface PaginatedResult<T> {
  items: T[];
  pageNumber: number;
  totalPages: number;
  totalCount: number;
  isSuccess: boolean;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}

export enum NotificationType {
  Info = 'Info',
  Success = 'Success',
  Warning = 'Warning',
  Error = 'Error'
}

export interface NotificationDto {
  id: string;
  title: string;
  message: string;
  type: NotificationType;
  isRead: boolean;
  createdAt: string;
  relatedEntityId?: string;
  relatedEntityType?: string;
}