"use client";

import { useState } from "react";
import { Plus, Check, ChevronsUpDown, Loader2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
    DialogTrigger,
} from "@/components/ui/dialog";
import {
    Command,
    CommandEmpty,
    CommandGroup,
    CommandInput,
    CommandItem,
    CommandList,
} from "@/components/ui/command";
import {
    Popover,
    PopoverContent,
    PopoverTrigger,
} from "@/components/ui/popover";
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select";
import { Label } from "@/components/ui/label";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { cn, getInitials } from "@/lib/utils";
import { useQuery } from "@tanstack/react-query";
import { userService } from "@/features/users/api/user-service";
import { UserDto } from "@/types/api-types";
import { WorkspaceRole } from "@/types/enums";

interface AddWorkspaceMemberDialogProps {
    onAdd: (userId: string, role: WorkspaceRole) => Promise<void>;
    isLoading: boolean;
}

export const AddWorkspaceMemberDialog = ({ onAdd, isLoading }: AddWorkspaceMemberDialogProps) => {
    const [open, setOpen] = useState(false);
    const [comboboxOpen, setComboboxOpen] = useState(false);

    const [selectedUserId, setSelectedUserId] = useState("");
    const [selectedRole, setSelectedRole] = useState<string>(String(WorkspaceRole.Member));

    const { data: result, isLoading: isUsersLoading } = useQuery({
        queryKey: ['system-users-select'],
        queryFn: () => userService.getAll(1, 100),
    });

    const users: UserDto[] = result?.items || (Array.isArray((result as any)?.data) ? (result as any).data : []) || [];

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!selectedUserId) return;

        await onAdd(selectedUserId, Number(selectedRole));

        setSelectedUserId("");
        setSelectedRole(String(WorkspaceRole.Member));
        setOpen(false);
    };

    const selectedUser = users.find(u => u.id === selectedUserId);

    return (
        <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
                <Button size="sm" variant="outline" className="gap-2 h-8">
                    <Plus className="h-3.5 w-3.5" />
                    Add Member
                </Button>
            </DialogTrigger>

            <DialogContent className="sm:max-w-[425px] overflow-visible">
                <form onSubmit={handleSubmit}>
                    <DialogHeader>
                        <DialogTitle>Add Workspace Member</DialogTitle>
                        <DialogDescription>
                            Select a user and assign a role to add them to the team.
                        </DialogDescription>
                    </DialogHeader>

                    <div className="grid gap-4 py-4">
                        <div className="grid gap-2">
                            <Label>Select User</Label>
                            <Popover open={comboboxOpen} onOpenChange={setComboboxOpen} modal={true}>
                                <PopoverTrigger asChild>
                                    <Button
                                        variant="outline"
                                        role="combobox"
                                        aria-expanded={comboboxOpen}
                                        className="w-full justify-between h-auto py-2 px-3"
                                        disabled={isUsersLoading}
                                    >
                                        {selectedUser ? (
                                            <div className="flex items-center gap-2 text-left w-full overflow-hidden">
                                                <Avatar className="h-6 w-6 shrink-0">
                                                    <AvatarFallback className="text-[10px]">
                                                        {getInitials(selectedUser.fullName)}
                                                    </AvatarFallback>
                                                </Avatar>
                                                <div className="flex flex-col truncate">
                                                    <span className="text-sm font-medium truncate">{selectedUser.fullName}</span>
                                                    <span className="text-xs text-muted-foreground truncate">{selectedUser.email}</span>
                                                </div>
                                            </div>
                                        ) : (
                                            <span className="text-muted-foreground">
                                                {isUsersLoading ? "Loading..." : "Search user..."}
                                            </span>
                                        )}
                                        <ChevronsUpDown className="ml-2 h-4 w-4 shrink-0 opacity-50" />
                                    </Button>
                                </PopoverTrigger>

                                <PopoverContent
                                    className="w-[--radix-popover-trigger-width] p-0"
                                    align="start"
                                >
                                    <Command>
                                        <CommandInput placeholder="Name or email..." />
                                        <CommandList className="max-h-[200px] overflow-y-auto">
                                            <CommandEmpty>No user found.</CommandEmpty>
                                            <CommandGroup>
                                                {users.map((user) => (
                                                    <CommandItem
                                                        key={user.id}
                                                        value={user.fullName + " " + user.email}
                                                        onSelect={() => {
                                                            setSelectedUserId(user.id === selectedUserId ? "" : user.id);
                                                            setComboboxOpen(false);
                                                        }}
                                                    >
                                                        <Check
                                                            className={cn(
                                                                "mr-2 h-4 w-4",
                                                                selectedUserId === user.id ? "opacity-100" : "opacity-0"
                                                            )}
                                                        />
                                                        <div className="flex items-center gap-2 w-full overflow-hidden">
                                                            <Avatar className="h-8 w-8 shrink-0">
                                                                <AvatarFallback>{getInitials(user.fullName)}</AvatarFallback>
                                                            </Avatar>
                                                            <div className="flex flex-col truncate">
                                                                <span className="font-medium">{user.fullName}</span>
                                                                <span className="text-xs text-muted-foreground">{user.email}</span>
                                                            </div>
                                                        </div>
                                                    </CommandItem>
                                                ))}
                                            </CommandGroup>
                                        </CommandList>
                                    </Command>
                                </PopoverContent>
                            </Popover>
                        </div>

                        <div className="grid gap-2">
                            <Label>Role</Label>
                            <Select
                                value={selectedRole}
                                onValueChange={setSelectedRole}
                            >
                                <SelectTrigger>
                                    <SelectValue placeholder="Select a role" />
                                </SelectTrigger>
                                <SelectContent>
                                    <SelectItem value={String(WorkspaceRole.Admin)}>Admin</SelectItem>
                                    <SelectItem value={String(WorkspaceRole.KnowledgeManager)}>Knowledge Manager</SelectItem>
                                    <SelectItem value={String(WorkspaceRole.Member)}>Member</SelectItem>
                                    <SelectItem value={String(WorkspaceRole.Viewer)}>Viewer</SelectItem>
                                </SelectContent>
                            </Select>
                        </div>
                    </div>

                    <DialogFooter>
                        <Button type="button" variant="outline" onClick={() => setOpen(false)} disabled={isLoading}>
                            Cancel
                        </Button>
                        <Button type="submit" disabled={isLoading || !selectedUserId}>
                            {isLoading && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            Add
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    );
};