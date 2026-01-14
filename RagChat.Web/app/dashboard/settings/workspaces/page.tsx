"use client";

import { useState } from "react";
import { useSuspenseQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { workspaceService, CreateWorkspaceRequest, UpdateWorkspaceRequest } from "@/features/workspaces/api/workspace-service";
import { WorkspaceList } from "@/features/workspaces/components/workspace-list";
import { WorkspaceDialog } from "@/features/workspaces/components/workspace-dialog";
import { WorkspaceDto } from "@/types/api-types";
import { Building2, Plus, Loader2 } from "lucide-react";
import { Button } from "@/components/ui/button";

export default function WorkspacesPage() {
    const queryClient = useQueryClient();
    const [isDialogOpen, setIsDialogOpen] = useState(false);
    const [editingWorkspace, setEditingWorkspace] = useState<WorkspaceDto | null>(null);

    const { data: result, isLoading } = useSuspenseQuery({
        queryKey: ['workspaces-list'],
        queryFn: () => workspaceService.getAll(),
    });

    const workspaces = result.items || [];

    const createMutation = useMutation({
        mutationFn: (data: CreateWorkspaceRequest) => workspaceService.create(data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['workspaces-list'] });
            queryClient.invalidateQueries({ queryKey: ['workspaces'] });
            toast.success("Workspace created successfully");
            setIsDialogOpen(false);
        },
        onError: (err: any) => toast.error(err?.message || "Failed to create workspace")
    });

    const updateMutation = useMutation({
        mutationFn: (data: UpdateWorkspaceRequest) => workspaceService.update(data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['workspaces-list'] });
            queryClient.invalidateQueries({ queryKey: ['workspaces'] });
            toast.success("Workspace updated successfully");
            setIsDialogOpen(false);
            setEditingWorkspace(null);
        },
        onError: (err: any) => toast.error(err?.message || "Failed to update workspace")
    });

    const deleteMutation = useMutation({
        mutationFn: (id: string) => workspaceService.delete(id),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['workspaces-list'] });
            queryClient.invalidateQueries({ queryKey: ['workspaces'] });
            toast.success("Workspace deleted");
        },
        onError: (err: any) => toast.error(err?.message || "Failed to delete workspace")
    });

    const handleCreate = () => {
        setEditingWorkspace(null);
        setIsDialogOpen(true);
    };

    const handleEdit = (workspace: WorkspaceDto) => {
        setEditingWorkspace(workspace);
        setIsDialogOpen(true);
    };

    const handleDelete = (id: string) => {
        deleteMutation.mutate(id);
    };

    const handleFormSubmit = async (data: CreateWorkspaceRequest) => {
        if (editingWorkspace) {
            await updateMutation.mutateAsync({ ...data, id: editingWorkspace.id });
        } else {
            await createMutation.mutateAsync(data);
        }
    };

    if (isLoading) return <Loader2 className="animate-spin m-auto" />;

    return (
        <div className="space-y-6 p-6 max-w-6xl mx-auto">
            <div className="flex items-center justify-between border-b pb-4">
                <div className="flex items-center space-x-4">
                    <div className="p-3 bg-orange-100 rounded-xl">
                        <Building2 className="h-6 w-6 text-orange-600" />
                    </div>
                    <div>
                        <h2 className="text-2xl font-bold tracking-tight text-gray-900">Workspaces</h2>
                        <p className="text-sm text-gray-500">
                            Manage all workspaces within your organization.
                        </p>
                    </div>
                </div>

                <Button onClick={handleCreate} className="gap-2">
                    <Plus className="h-4 w-4" />
                    Add Workspace
                </Button>
            </div>

            <WorkspaceList
                workspaces={workspaces}
                onEdit={handleEdit}
                onDelete={handleDelete}
            />

            <WorkspaceDialog
                open={isDialogOpen}
                onOpenChange={setIsDialogOpen}
                onSubmit={handleFormSubmit}
                initialData={editingWorkspace}
                isLoading={createMutation.isPending || updateMutation.isPending}
            />
        </div>
    );
}