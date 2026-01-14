"use client";

import { useState } from "react";
import { FileUploader } from "@/features/documents/components/file-uploader";
import { DocumentList } from "@/features/documents/components/document-list";
import { useAuthStore } from "@/store/use-auth-store";
import { documentService } from "@/features/documents/api/document-service";
import { toast } from "sonner";
import { useSuspenseQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { WorkspaceRole } from "@/types/enums";
import { RefreshCw } from "lucide-react";
import { Button } from "@/components/ui/button";
import { DocumentDto } from "@/types/api-types";

export default function DocumentsPage() {
    const { activeWorkspace } = useAuthStore();

    if (!activeWorkspace) {
        return (
            <div className="flex h-[400px] items-center justify-center border-2 border-dashed rounded-lg bg-gray-50">
                <div className="text-center text-muted-foreground">
                    <p>Please select a <strong>Workspace</strong> to manage documents.</p>
                </div>
            </div>
        );
    }

    const currentUserRole = (activeWorkspace as any).userRole || 
                            (activeWorkspace as any).myRole || 
                            WorkspaceRole.Viewer;

    return (
        <DocumentsContent
            workspaceId={activeWorkspace.id}
            workspaceName={activeWorkspace.name}
            userRole={currentUserRole}
        />
    );
}

function DocumentsContent({
    workspaceId,
    workspaceName,
    userRole
}: {
    workspaceId: string,
    workspaceName: string,
    userRole: WorkspaceRole
}) {
    const queryClient = useQueryClient();
    const [isUploading, setIsUploading] = useState(false);

    const { data: result, refetch, isRefetching } = useSuspenseQuery({
        queryKey: ['documents', workspaceId],
        queryFn: () => documentService.getAll(workspaceId),
    });

    const documents: DocumentDto[] = result.items || [];

    const canUpload = [
        WorkspaceRole.Owner, 
        WorkspaceRole.Admin, 
        WorkspaceRole.KnowledgeManager
    ].includes(userRole);

    const uploadMutation = useMutation({
        mutationFn: ({ file, wId }: { file: File; wId: string }) => documentService.upload(file, wId),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['documents', workspaceId] });

            setTimeout(() => {
                queryClient.invalidateQueries({ queryKey: ['documents', workspaceId] });
            }, 1500);
        }
    });

    const deleteMutation = useMutation({
        mutationFn: (id: string) => documentService.delete(id),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['documents', workspaceId] });
            toast.success("Document deleted");
        },
        onError: (error: any) => {
            toast.error("Delete failed: " + (error?.message || "Unknown error"));
        }
    });

    const handleUpload = async (files: File[]) => {
        setIsUploading(true);
        const toastId = toast.loading(`Uploading ${files.length} files...`);

        try {
            const uploadPromises = files.map(file =>
                uploadMutation.mutateAsync({ file, wId: workspaceId })
            );

            const results = await Promise.allSettled(uploadPromises);
            const successCount = results.filter(r => r.status === 'fulfilled').length;
            const failCount = results.filter(r => r.status === 'rejected').length;

            if (failCount === 0) {
                toast.success(`${successCount} files queued for processing`, { id: toastId });
            } else if (successCount > 0) {
                toast.warning(`${successCount} uploaded, ${failCount} failed`, { id: toastId });
            } else {
                toast.error("Upload failed", { id: toastId });
            }
        } catch (error) {
            console.error(error);
            toast.error("An unexpected error occurred", { id: toastId });
        } finally {
            setIsUploading(false);
        }
    };

    const handleDelete = (id: string) => {
        deleteMutation.mutate(id);
    };

    return (
        <div className="space-y-6 p-6 h-full overflow-y-auto">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-2xl font-bold tracking-tight">Documents</h2>
                    <p className="text-muted-foreground">
                        Manage files in the {workspaceName} workspace.
                    </p>
                </div>

                <Button
                    variant="outline"
                    size="icon"
                    onClick={() => refetch()}
                    disabled={isRefetching}
                    title="Refresh List"
                >
                    <RefreshCw className={`h-4 w-4 ${isRefetching ? 'animate-spin' : ''}`} />
                </Button>
            </div>

            {canUpload && (
                <FileUploader onUpload={handleUpload} isUploading={isUploading} />
            )}

            <DocumentList
                documents={documents}
                onDelete={handleDelete}
                userRole={userRole}
            />
        </div>
    );
}