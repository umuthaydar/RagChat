"use client";

import { UserDto } from "@/types/api-types";
import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
} from "@/components/ui/table";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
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
import { Power, Shield, Ban, CheckCircle, Trash2, Pencil } from "lucide-react";
import { getInitials } from "@/lib/utils";
import { useAuthStore } from "@/store/use-auth-store";

export interface ExtendedUserDto extends UserDto {
    isActive?: boolean;
    role?: string;
    firstName?: string;
    lastName?: string;
}

interface UserListProps {
    users: ExtendedUserDto[];
    onToggleStatus?: (userId: string, currentStatus: boolean) => void;
    onDeleteUser?: (userId: string) => void;
    onEditUser?: (user: ExtendedUserDto) => void;
    isToggling?: boolean;
    isDeleting?: boolean;
}

export const UserList = ({
    users,
    onToggleStatus,
    onDeleteUser,
    onEditUser,
    isToggling = false,
    isDeleting = false
}: UserListProps) => {
    const { user: currentUser } = useAuthStore();
    const safeUsers = Array.isArray(users) ? users : [];

    return (
        <div className="border rounded-lg bg-white shadow-sm overflow-hidden">
            <Table>
                <TableHeader>
                    <TableRow className="bg-gray-50/50">
                        <TableHead className="w-[300px]">User Info</TableHead>
                        <TableHead>Email</TableHead>
                        <TableHead>System Role</TableHead>
                        <TableHead>Status</TableHead>
                        <TableHead className="text-right">Actions</TableHead>
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {safeUsers.length === 0 ? (
                        <TableRow>
                            <TableCell colSpan={5} className="h-32 text-center text-gray-500 italic">
                                No users found in the system.
                            </TableCell>
                        </TableRow>
                    ) : (
                        safeUsers.map((user) => {
                            const isMe = user.id === currentUser?.id;
                            const isActive = user.isActive ?? true;
                            const role = user.role || "User";

                            return (
                                <TableRow key={user.id} className={!isActive ? "bg-gray-50/60" : ""}>
                                    <TableCell className="flex items-center gap-3">
                                        <Avatar className={`h-9 w-9 border ${!isActive ? 'grayscale opacity-70' : 'border-gray-100'}`}>
                                            <AvatarFallback className={isActive ? "bg-primary/10 text-primary" : "bg-gray-200 text-gray-500"}>
                                                {getInitials(user.fullName)}
                                            </AvatarFallback>
                                        </Avatar>
                                        <div className="flex flex-col">
                                            <span className={`font-medium text-sm flex items-center gap-2 ${!isActive ? 'text-gray-500' : 'text-gray-900'}`}>
                                                {user.fullName}
                                                {isMe && <Badge variant="secondary" className="text-[10px] h-4 px-1">You</Badge>}
                                            </span>
                                        </div>
                                    </TableCell>

                                    <TableCell className="text-gray-500 text-sm">
                                        {user.email}
                                    </TableCell>

                                    <TableCell>
                                        <div className="flex items-center gap-1.5 text-sm text-gray-600">
                                            <Shield className="w-3.5 h-3.5 text-gray-400" />
                                            {role}
                                        </div>
                                    </TableCell>

                                    <TableCell>
                                        <Badge
                                            variant={isActive ? "outline" : "secondary"}
                                            className={`font-normal ${isActive ? "text-green-600 border-green-200 bg-green-50" : "text-gray-500"}`}
                                        >
                                            {isActive ? (
                                                <><CheckCircle className="w-3 h-3 mr-1" /> Active</>
                                            ) : (
                                                <><Ban className="w-3 h-3 mr-1" /> Inactive</>
                                            )}
                                        </Badge>
                                    </TableCell>

                                    <TableCell className="text-right">
                                        <div className="flex items-center justify-end gap-2">

                                            {onEditUser && !isMe && (
                                                <Button
                                                    variant="ghost"
                                                    size="icon"
                                                    onClick={() => onEditUser(user)}
                                                    className="text-gray-400 hover:text-blue-600 hover:bg-blue-50"
                                                    title="Edit User"
                                                >
                                                    <Pencil className="h-4 w-4" />
                                                </Button>
                                            )}

                                            {onToggleStatus && !isMe && (
                                                <AlertDialog>
                                                    <AlertDialogTrigger asChild>
                                                        <Button
                                                            variant="ghost"
                                                            size="icon"
                                                            disabled={isToggling}
                                                            className={
                                                                isActive
                                                                    ? "text-gray-400 hover:text-orange-600 hover:bg-orange-50"
                                                                    : "text-green-600 hover:text-green-800 hover:bg-green-50"
                                                            }
                                                            title={isActive ? "Deactivate" : "Activate"}
                                                        >
                                                            <Power className="h-4 w-4" />
                                                        </Button>
                                                    </AlertDialogTrigger>
                                                    <AlertDialogContent>
                                                        <AlertDialogHeader>
                                                            <AlertDialogTitle>
                                                                {isActive ? "Deactivate User Access?" : "Reactivate User Access?"}
                                                            </AlertDialogTitle>
                                                            <AlertDialogDescription className="text-gray-600">
                                                                Are you sure you want to {isActive ? "deactivate" : "activate"} <strong>{user.fullName}</strong>?
                                                            </AlertDialogDescription>
                                                        </AlertDialogHeader>
                                                        <AlertDialogFooter>
                                                            <AlertDialogCancel>Cancel</AlertDialogCancel>
                                                            <AlertDialogAction
                                                                onClick={() => onToggleStatus(user.id, isActive)}
                                                                className={isActive ? "bg-orange-600 hover:bg-orange-700" : "bg-green-600 hover:bg-green-700"}
                                                            >
                                                                Confirm
                                                            </AlertDialogAction>
                                                        </AlertDialogFooter>
                                                    </AlertDialogContent>
                                                </AlertDialog>
                                            )}

                                            {onDeleteUser && !isMe && (
                                                <AlertDialog>
                                                    <AlertDialogTrigger asChild>
                                                        <Button
                                                            variant="ghost"
                                                            size="icon"
                                                            disabled={isDeleting}
                                                            className="text-gray-400 hover:text-red-600 hover:bg-red-50"
                                                            title="Delete User"
                                                        >
                                                            <Trash2 className="h-4 w-4" />
                                                        </Button>
                                                    </AlertDialogTrigger>
                                                    <AlertDialogContent>
                                                        <AlertDialogHeader>
                                                            <AlertDialogTitle className="text-red-600">Delete User Permanently?</AlertDialogTitle>
                                                            <AlertDialogDescription>
                                                                This action cannot be undone. <strong>{user.fullName}</strong> will be removed.
                                                            </AlertDialogDescription>
                                                        </AlertDialogHeader>
                                                        <AlertDialogFooter>
                                                            <AlertDialogCancel>Cancel</AlertDialogCancel>
                                                            <AlertDialogAction
                                                                onClick={() => onDeleteUser(user.id)}
                                                                className="bg-red-600 hover:bg-red-700 text-white"
                                                            >
                                                                {isDeleting ? "Deleting..." : "Delete User"}
                                                            </AlertDialogAction>
                                                        </AlertDialogFooter>
                                                    </AlertDialogContent>
                                                </AlertDialog>
                                            )}
                                        </div>
                                    </TableCell>
                                </TableRow>
                            );
                        })
                    )}
                </TableBody>
            </Table>
        </div>
    );
};