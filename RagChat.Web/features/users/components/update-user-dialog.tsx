"use client";

import { useState, useEffect } from "react";
import { Loader2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog";
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select";
import { UserDto } from "@/types/api-types";

export interface UpdateUserRequest {
    userId: string;
    firstName: string;
    lastName: string;
    role: string;
}

interface UpdateUserDialogProps {
    user: UserDto | null;
    open: boolean;
    onOpenChange: (open: boolean) => void;
    onUpdate: (data: UpdateUserRequest) => Promise<void>;
    isLoading: boolean;
}

export const UpdateUserDialog = ({
    user,
    open,
    onOpenChange,
    onUpdate,
    isLoading
}: UpdateUserDialogProps) => {
    const [formData, setFormData] = useState<Omit<UpdateUserRequest, "userId">>({
        firstName: "",
        lastName: "",
        role: "User"
    });

    useEffect(() => {
        if (user) {
            const [first, ...rest] = user.fullName.split(" ");
            const last = rest.join(" ");

            setFormData({
                firstName: (user as any).firstName || first || "",
                lastName: (user as any).lastName || last || "",
                role: (user as any).role || "User"
            });
        }
    }, [user]);

    const handleChange = (field: keyof typeof formData, value: string) => {
        setFormData(prev => ({ ...prev, [field]: value }));
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!user || !formData.firstName || !formData.lastName) return;

        await onUpdate({
            userId: user.id,
            ...formData
        });

        onOpenChange(false);
    };

    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="sm:max-w-[425px]">
                <form onSubmit={handleSubmit}>
                    <DialogHeader>
                        <DialogTitle>Edit User</DialogTitle>
                        <DialogDescription>
                            Update profile details and system role.
                        </DialogDescription>
                    </DialogHeader>

                    <div className="grid gap-4 py-4">
                        <div className="grid grid-cols-2 gap-4">
                            <div className="grid gap-2">
                                <Label htmlFor="edit-firstName">First Name</Label>
                                <Input
                                    id="edit-firstName"
                                    value={formData.firstName}
                                    onChange={(e) => handleChange("firstName", e.target.value)}
                                    required
                                />
                            </div>
                            <div className="grid gap-2">
                                <Label htmlFor="edit-lastName">Last Name</Label>
                                <Input
                                    id="edit-lastName"
                                    value={formData.lastName}
                                    onChange={(e) => handleChange("lastName", e.target.value)}
                                    required
                                />
                            </div>
                        </div>

                        <div className="grid gap-2">
                            <Label htmlFor="edit-email">Email</Label>
                            <Input
                                id="edit-email"
                                type="email"
                                value={user?.email || ""}
                                disabled={true}
                                className="bg-gray-100 text-gray-500"
                            />
                        </div>

                        <div className="grid gap-2">
                            <Label htmlFor="edit-role">System Role</Label>
                            <Select
                                value={formData.role}
                                onValueChange={(val) => handleChange("role", val)}
                            >
                                <SelectTrigger>
                                    <SelectValue placeholder="Select a role" />
                                </SelectTrigger>
                                <SelectContent>
                                    <SelectItem value="PlatformUser">Platform User</SelectItem>
                                    <SelectItem value="Admin">Admin</SelectItem>
                                </SelectContent>
                            </Select>
                        </div>
                    </div>

                    <DialogFooter>
                        <Button type="button" variant="outline" onClick={() => onOpenChange(false)} disabled={isLoading}>
                            Cancel
                        </Button>
                        <Button type="submit" disabled={isLoading}>
                            {isLoading && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                            Save Changes
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    );
};