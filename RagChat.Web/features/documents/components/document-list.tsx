"use client";

import { DocumentDto } from "@/types/api-types";
import { WorkspaceRole } from "@/types/enums";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow
} from "@/components/ui/table";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { FileText, Trash2, FileSpreadsheet, File } from "lucide-react";
import { formatBytes } from "@/lib/utils";

interface DocumentListProps {
  documents?: DocumentDto[];
  onDelete: (id: string) => void;
  userRole: WorkspaceRole;
}

const getFileIcon = (type: string | undefined | null) => {
  if (!type) return <File className="text-gray-400" />;
  const lowerType = type.toLowerCase();
  if (lowerType.includes("pdf")) return <FileText className="text-red-500" />;
  if (lowerType.includes("sheet") || lowerType.includes("excel") || lowerType.includes("spreadsheet")) return <FileSpreadsheet className="text-green-600" />;
  return <File className="text-blue-500" />;
};

const formatDate = (dateString: string) => {
  if (!dateString) return "-";
  return new Date(dateString).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
};

const getStatusColor = (status: string) => {
  switch (status?.toLowerCase()) {
    case 'completed':
    case 'ready':
      return 'bg-green-100 text-green-700 hover:bg-green-100';
    case 'processing':
      return 'bg-yellow-100 text-yellow-700 hover:bg-yellow-100';
    case 'failed':
      return 'bg-red-100 text-red-700 hover:bg-red-100';
    default:
      return 'bg-gray-100 text-gray-700 hover:bg-gray-100';
  }
};

export const DocumentList = ({ documents, onDelete, userRole }: DocumentListProps) => {
  const safeDocuments = Array.isArray(documents) ? documents : [];

  const canDelete = [WorkspaceRole.Owner, WorkspaceRole.Admin, WorkspaceRole.KnowledgeManager].includes(userRole);

  return (
    <div className="border rounded-lg bg-white shadow-sm overflow-hidden">
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead className="w-[50px]"></TableHead>
            <TableHead>File Name</TableHead>
            <TableHead>Size</TableHead>
            <TableHead>Type</TableHead>
            <TableHead>Uploaded At</TableHead>
            <TableHead>Status</TableHead>
            <TableHead className="text-right">Actions</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {safeDocuments.length === 0 ? (
            <TableRow>
              <TableCell colSpan={7} className="h-32 text-center text-gray-500">
                <div className="flex flex-col items-center justify-center gap-2">
                  <File className="h-8 w-8 text-gray-300" />
                  <p>No documents uploaded yet.</p>
                </div>
              </TableCell>
            </TableRow>
          ) : (
            safeDocuments.map((doc) => (
              <TableRow key={doc.id}>
                <TableCell>{getFileIcon(doc.fileType)}</TableCell>
                <TableCell className="font-medium max-w-[200px] truncate" title={doc.title}>
                  {doc.title}
                </TableCell>
                <TableCell>{formatBytes(doc.fileSize)}</TableCell>
                <TableCell>{doc.documentType || doc.fileType}</TableCell>
                <TableCell>{formatDate(doc.createdAt)}</TableCell>
                <TableCell>
                  <Badge variant="secondary" className={getStatusColor(doc.status)}>
                    {doc.status}
                  </Badge>
                </TableCell>
                <TableCell className="text-right">
                  {canDelete && (
                    <AlertDialog>
                      <AlertDialogTrigger asChild>
                        <Button
                          variant="ghost"
                          size="icon"
                          className="text-gray-400 hover:text-red-600 hover:bg-red-50"
                        >
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </AlertDialogTrigger>
                      <AlertDialogContent>
                        <AlertDialogHeader>
                          <AlertDialogTitle>Are you sure you want to delete this document?</AlertDialogTitle>
                          <AlertDialogDescription>
                            This action cannot be undone. The file <strong>{doc.fileName}</strong> will be permanently deleted.
                          </AlertDialogDescription>
                        </AlertDialogHeader>
                        <AlertDialogFooter>
                          <AlertDialogCancel>Cancel</AlertDialogCancel>
                          <AlertDialogAction
                            onClick={() => onDelete(doc.id)}
                            className="bg-red-600 hover:bg-red-700 text-white focus:ring-red-600"
                          >
                            Delete
                          </AlertDialogAction>
                        </AlertDialogFooter>
                      </AlertDialogContent>
                    </AlertDialog>
                  )}
                </TableCell>
              </TableRow>
            ))
          )}
        </TableBody>
      </Table>
    </div>
  );
};