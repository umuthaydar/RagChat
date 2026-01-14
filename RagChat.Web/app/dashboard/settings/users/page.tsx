"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { userService, CreateUserRequest } from "@/features/users/api/user-service";
import { UserList } from "@/features/users/components/user-list";
import { CreateUserDialog } from "@/features/users/components/create-user-dialog";
import { UpdateUserDialog, UpdateUserRequest } from "@/features/users/components/update-user-dialog";
import { Users, Loader2 } from "lucide-react";
import { UserDto } from "@/types/api-types";

export default function UsersPage() {
    const queryClient = useQueryClient();

    const [editingUser, setEditingUser] = useState<UserDto | null>(null);
    const [isEditOpen, setIsEditOpen] = useState(false);

    const { data: result, isLoading } = useQuery({
        queryKey: ['system-users'],
        queryFn: () => userService.getAll(),
    });

    const users = result?.items || [];

    const createUserMutation = useMutation({
        mutationFn: (data: CreateUserRequest) => userService.create(data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['system-users'] });
            toast.success("User created successfully");
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Failed to create user");
        }
    });

    const updateUserMutation = useMutation({
        mutationFn: (data: UpdateUserRequest) => userService.updateProfile(data),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['system-users'] });
            toast.success("User updated successfully");
            setIsEditOpen(false);
            setEditingUser(null);
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Failed to update user");
        }
    });

    const toggleStatusMutation = useMutation({
        mutationFn: ({ userId, isActive }: { userId: string, isActive: boolean }) =>
            userService.toggleStatus(userId, isActive),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['system-users'] });
            toast.success("User status updated successfully");
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Operation failed");
        }
    });

    const deleteUserMutation = useMutation({
        mutationFn: (userId: string) => userService.remove(userId),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['system-users'] });
            toast.success("User deleted successfully");
        },
        onError: (err: any) => {
            toast.error(err?.response?.data?.error?.message || "Failed to delete user");
        }
    });

    const handleCreateUser = async (data: CreateUserRequest) => {
        await createUserMutation.mutateAsync(data);
    };

    const handleUpdateUser = async (data: UpdateUserRequest) => {
        await updateUserMutation.mutateAsync(data);
    };

    const handleEditClick = (user: UserDto) => {
        setEditingUser(user);
        setIsEditOpen(true);
    };

    const handleToggleStatus = (userId: string, currentStatus: boolean) => {
        toggleStatusMutation.mutate({ userId, isActive: !currentStatus });
    };

    const handleDeleteUser = (userId: string) => {
        deleteUserMutation.mutate(userId);
    };

    if (isLoading) {
        return (
            <div className="flex flex-col items-center justify-center h-[50vh]">
                <Loader2 className="h-8 w-8 animate-spin text-primary mb-4" />
                <p className="text-gray-500">Loading system users...</p>
            </div>
        );
    }

    return (
        <div className="space-y-6 p-6 max-w-6xl mx-auto">
            <div className="flex items-center justify-between border-b border-gray-100 pb-6">
                <div className="flex items-center space-x-4">
                    <div className="p-3 bg-blue-50 rounded-xl border border-blue-100">
                        <Users className="h-6 w-6 text-blue-600" />
                    </div>
                    <div>
                        <h2 className="text-2xl font-bold tracking-tight text-gray-900">System Users</h2>
                        <p className="text-sm text-gray-500 mt-1">
                            Manage all registered users, control access, and update profiles.
                        </p>
                    </div>
                </div>

                <CreateUserDialog
                    onCreate={handleCreateUser}
                    isLoading={createUserMutation.isPending}
                />
            </div>

            <UserList
                users={users}
                onToggleStatus={handleToggleStatus}
                onDeleteUser={handleDeleteUser}
                onEditUser={handleEditClick}
                isToggling={toggleStatusMutation.isPending}
                isDeleting={deleteUserMutation.isPending}
            />

            <UpdateUserDialog
                open={isEditOpen}
                onOpenChange={setIsEditOpen}
                user={editingUser}
                onUpdate={handleUpdateUser}
                isLoading={updateUserMutation.isPending}
            />
        </div>
    );
}