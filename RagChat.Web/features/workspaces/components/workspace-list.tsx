"use client";

import { useState } from "react";
import { WorkspaceDto } from "@/types/api-types";
import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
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
import { Edit2, Trash2, Building2, ChevronRight, ChevronDown } from "lucide-react";
import { cn } from "@/lib/utils";
import { WorkspaceMembersSubList } from "./workspace-members-sublist";

interface WorkspaceListProps {
    workspaces: WorkspaceDto[];
    onEdit: (workspace: WorkspaceDto) => void;
    onDelete: (id: string) => void;
}

export const WorkspaceList = ({ workspaces, onEdit, onDelete }: WorkspaceListProps) => {
    const safeWorkspaces = Array.isArray(workspaces) ? workspaces : [];

    return (
        <div className="border rounded-lg bg-white shadow-sm overflow-hidden">
            <Table>
                <TableHeader>
                    <TableRow>
                        <TableHead className="w-[40px]" />
                        <TableHead>Workspace Name</TableHead>
                        <TableHead>Description</TableHead>
                        <TableHead>Created At</TableHead>
                        <TableHead className="text-right">Actions</TableHead>
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {safeWorkspaces.length === 0 ? (
                        <TableRow>
                            <TableCell colSpan={5} className="h-32 text-center text-gray-500">
                                <div className="flex flex-col items-center justify-center">
                                    <Building2 className="h-8 w-8 text-gray-300 mb-2" />
                                    <p>No workspaces found.</p>
                                </div>
                            </TableCell>
                        </TableRow>
                    ) : (
                        safeWorkspaces.map((ws) => (
                            <WorkspaceRow
                                key={ws.id}
                                workspace={ws}
                                onEdit={onEdit}
                                onDelete={onDelete}
                            />
                        ))
                    )}
                </TableBody>
            </Table>
        </div>
    );
};

const WorkspaceRow = ({
    workspace,
    onEdit,
    onDelete
}: {
    workspace: WorkspaceDto,
    onEdit: (w: WorkspaceDto) => void,
    onDelete: (id: string) => void
}) => {
    const [isExpanded, setIsExpanded] = useState(false);

    return (
        <>
            <TableRow className={cn("transition-colors", isExpanded && "bg-gray-50/50")}>
                <TableCell>
                    <Button
                        variant="ghost"
                        size="icon"
                        className="h-6 w-6 p-0 hover:bg-gray-200"
                        onClick={() => setIsExpanded(!isExpanded)}
                    >
                        {isExpanded ? (
                            <ChevronDown className="h-4 w-4 text-gray-600" />
                        ) : (
                            <ChevronRight className="h-4 w-4 text-gray-400" />
                        )}
                    </Button>
                </TableCell>
                <TableCell className="font-medium">
                    <div className="flex items-center gap-2">
                        <div className="h-8 w-8 rounded bg-primary/10 flex items-center justify-center text-primary font-bold text-xs">
                            {workspace.name.substring(0, 2).toUpperCase()}
                        </div>
                        {workspace.name}
                    </div>
                </TableCell>
                <TableCell className="text-gray-500 max-w-[300px] truncate">
                    {workspace.description || "-"}
                </TableCell>
                <TableCell className="text-gray-500 text-sm">
                    {new Date(workspace.createdAt || new Date()).toLocaleDateString("en-US")}
                </TableCell>
                <TableCell className="text-right">
                    <div className="flex justify-end gap-2">
                        <Button
                            variant="ghost"
                            size="icon"
                            className="h-8 w-8 text-blue-600 hover:text-blue-700 hover:bg-blue-50"
                            onClick={() => onEdit(workspace)}
                        >
                            <Edit2 className="h-4 w-4" />
                        </Button>

                        <AlertDialog>
                            <AlertDialogTrigger asChild>
                                <Button
                                    variant="ghost"
                                    size="icon"
                                    className="h-8 w-8 text-gray-400 hover:text-red-600 hover:bg-red-50"
                                >
                                    <Trash2 className="h-4 w-4" />
                                </Button>
                            </AlertDialogTrigger>
                            <AlertDialogContent>
                                <AlertDialogHeader>
                                    <AlertDialogTitle>Are you sure you want to delete this workspace?</AlertDialogTitle>
                                    <AlertDialogDescription>
                                        This action cannot be undone. <strong>{workspace.name}</strong> and all documents inside will be permanently deleted.
                                    </AlertDialogDescription>
                                </AlertDialogHeader>
                                <AlertDialogFooter>
                                    <AlertDialogCancel>Cancel</AlertDialogCancel>
                                    <AlertDialogAction
                                        onClick={() => onDelete(workspace.id)}
                                        className="bg-red-600 hover:bg-red-700 text-white focus:ring-red-600"
                                    >
                                        Delete
                                    </AlertDialogAction>
                                </AlertDialogFooter>
                            </AlertDialogContent>
                        </AlertDialog>
                    </div>
                </TableCell>
            </TableRow>

            {isExpanded && (
                <TableRow className="bg-gray-50/50 hover:bg-gray-50/50">
                    <TableCell colSpan={5} className="p-4 pt-0 border-t-0">
                        <div className="pl-10">
                            <WorkspaceMembersSubList workspaceId={workspace.id} />
                        </div>
                    </TableCell>
                </TableRow>
            )}
        </>
    );
};