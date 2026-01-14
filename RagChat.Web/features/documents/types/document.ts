export type DocStatus = 'uploading' | 'processing' | 'ready' | 'error';

export interface Document {
  id: string;
  name: string;
  size: number;
  type: string;
  uploadedAt: Date;
  status: DocStatus;
}