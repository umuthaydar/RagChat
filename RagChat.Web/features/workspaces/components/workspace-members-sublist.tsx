"use client";

import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { membersService } from "@/features/workspaces/api/members-service";
import { Loader2, Shield, User, Trash2 } from "lucide-react";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { getInitials } from "@/lib/utils";
import { WorkspaceRole } from "@/types/enums";
import { AddWorkspaceMemberDialog } from "./add-workspace-member-dialog";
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

const roleLabels: Record<WorkspaceRole, string> = {
    [WorkspaceRole.Owner]: "Owner",
    [WorkspaceRole.Admin]: "Admin",
    [WorkspaceRole.KnowledgeManager]: "Knowledge Manager",
    [WorkspaceRole.Member]: "Member",
    [WorkspaceRole.Viewer]: "Viewer",
};

export const WorkspaceMembersSubList = ({ workspaceId }: { workspaceId: string }) => {
    const queryClient = useQueryClient();

    const { data: result, isLoading } = useQuery({
        queryKey: ['workspace-members', workspaceId],
        queryFn: () => membersService.getAll(workspaceId),
    });

    const members = result?.items || [];

    const addMemberMutation = useMutation({
        mutationFn: ({ userId, role }: { userId: string, role: WorkspaceRole }) =>
            membersService.add(workspaceId, userId, role),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['workspace-members', workspaceId] });
            toast.success("User added to workspace successfully");
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Failed to add user");
        }
    });

    const removeMemberMutation = useMutation({
        mutationFn: (userId: string) => membersService.remove(workspaceId, userId),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['workspace-members', workspaceId] });
            toast.success("Member removed from workspace");
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Failed to remove member");
        }
    });

    const handleAddMember = async (userId: string, role: WorkspaceRole) => {
        await addMemberMutation.mutateAsync({ userId, role });
    };

    if (isLoading) {
        return (
            <div className="flex items-center gap-2 text-sm text-gray-500 py-4 pl-4">
                <Loader2 className="h-4 w-4 animate-spin" /> Loading members...
            </div>
        );
    }

    return (
        <div className="bg-gray-50 p-4 rounded-md border border-gray-100 shadow-inner">
            <div className="flex items-center justify-between mb-4">
                <h4 className="text-xs font-semibold uppercase text-gray-500 flex items-center gap-2">
                    <User className="h-3 w-3" /> Workspace Members ({members.length})
                </h4>

                <AddWorkspaceMemberDialog
                    onAdd={handleAddMember}
                    isLoading={addMemberMutation.isPending}
                />
            </div>

            {members.length === 0 ? (
                <div className="text-sm text-gray-500 py-2">No members found in this workspace.</div>
            ) : (
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
                    {members.map((member: any) => (
                        <div key={member.userId} className="flex items-center justify-between gap-3 bg-white p-2 pl-3 rounded border border-gray-200 group hover:border-blue-300 transition-colors">
                            <div className="flex items-center gap-3 overflow-hidden">
                                <Avatar className="h-8 w-8 shrink-0">
                                    <AvatarImage src={member.avatarUrl} />
                                    <AvatarFallback className="text-xs">{getInitials(member.fullName)}</AvatarFallback>
                                </Avatar>
                                <div className="flex flex-col overflow-hidden">
                                    <span className="text-sm font-medium truncate" title={member.fullName}>
                                        {member.fullName}
                                    </span>
                                    <div className="flex items-center gap-2">
                                        <Badge variant="secondary" className="text-[10px] h-4 px-1 font-normal shrink-0">
                                            {member.role === WorkspaceRole.Owner && <Shield className="w-2 h-2 mr-1 text-orange-500" />}
                                            {roleLabels[member.role as WorkspaceRole] || "Unknown"}
                                        </Badge>
                                    </div>
                                </div>
                            </div>

                            {member.role !== WorkspaceRole.Owner && (
                                <AlertDialog>
                                    <AlertDialogTrigger asChild>
                                        <Button
                                            variant="ghost"
                                            size="icon"
                                            className="h-7 w-7 text-gray-400 hover:text-red-600 hover:bg-red-50 opacity-0 group-hover:opacity-100 transition-opacity"
                                        >
                                            <Trash2 className="h-4 w-4" />
                                        </Button>
                                    </AlertDialogTrigger>
                                    <AlertDialogContent>
                                        <AlertDialogHeader>
                                            <AlertDialogTitle>Are you sure?</AlertDialogTitle>
                                            <AlertDialogDescription>
                                                <b>{member.fullName}</b> will be removed from this workspace and will lose access to all related resources.
                                            </AlertDialogDescription>
                                        </AlertDialogHeader>
                                        <AlertDialogFooter>
                                            <AlertDialogCancel>Cancel</AlertDialogCancel>
                                            <AlertDialogAction
                                                className="bg-red-600 hover:bg-red-700 text-white"
                                                onClick={() => removeMemberMutation.mutate(member.userId)}
                                            >
                                                {removeMemberMutation.isPending ? "Removing..." : "Remove"}
                                            </AlertDialogAction>
                                        </AlertDialogFooter>
                                    </AlertDialogContent>
                                </AlertDialog>
                            )}
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
};