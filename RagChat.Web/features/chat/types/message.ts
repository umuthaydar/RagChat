export type MessageRole = 'User' | 'Assistant';

export interface Message {
  id: string;
  sender: MessageRole;
  content: string;
  createdAt: Date;
  citations?: Citation[];
}
export interface Citation {
    documentId: string;
    documentTitle: string;
    pageNumber?: number | null;
}