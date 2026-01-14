"use client";

import { useEffect, useMemo } from 'react';
import { useAuthStore } from '@/store/use-auth-store';
import { workspaceService } from '@/features/workspaces/api/workspace-service';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
    SelectGroup,
    SelectLabel
} from '@/components/ui/select';
import { useQuery } from '@tanstack/react-query';
import { Loader2, Building2 } from 'lucide-react';
import { toast } from 'sonner';
import { WorkspaceDto } from '@/types/api-types';

export function WorkspaceSelector() {
    const { activeWorkspace, setActiveWorkspace } = useAuthStore();

    const { data: result, isLoading, isError } = useQuery({
        queryKey: ['workspaces', 'selector'],
        queryFn: () => workspaceService.getAll(1, 50),
    });
    const workspaces: WorkspaceDto[] = useMemo(() => {
        return result?.items || [];
    }, [result]);

    useEffect(() => {
        if (isLoading || workspaces.length === 0) return;

        if (!activeWorkspace || !workspaces.some(w => w.id === activeWorkspace.id)) {
            setActiveWorkspace(workspaces[0]);
        }
    }, [workspaces, activeWorkspace, isLoading, setActiveWorkspace]);

    useEffect(() => {
        if (isError) {
            toast.error('Failed to load workspaces.');
        }
    }, [isError]);

    const handleValueChange = (value: string) => {
        const selected = workspaces.find((w) => w.id === value);
        if (selected) {
            setActiveWorkspace(selected);
        }
    };

    if (isLoading) {
        return (
            <div className="w-full h-10 border rounded-md flex items-center justify-center bg-white/5 border-white/10">
                <Loader2 className="h-4 w-4 animate-spin text-zinc-400" />
            </div>
        );
    }

    return (
        <Select
            value={activeWorkspace?.id || ''}
            onValueChange={handleValueChange}
        >
            <SelectTrigger
                className="w-full bg-white/5 border-white/10 text-white placeholder:text-zinc-400 focus:ring-1 focus:ring-white/20 focus:ring-offset-0 focus:ring-offset-transparent"
            >
                <div className="flex items-center gap-2 truncate">
                    <Building2 className="h-4 w-4 text-zinc-400 flex-shrink-0" />
                    <SelectValue placeholder="Select Workspace" />
                </div>
            </SelectTrigger>

            <SelectContent className="bg-[#1f2937] border-white/10 text-white min-w-[200px] z-[999]">
                <SelectGroup>
                    <SelectLabel className="text-zinc-400 text-xs uppercase tracking-wider">
                        Available Workspaces
                    </SelectLabel>

                    {workspaces.length === 0 ? (
                        <div className="p-3 text-sm text-zinc-500 text-center italic">
                            No workspaces found
                        </div>
                    ) : (
                        workspaces.map((ws) => (
                            <SelectItem
                                key={ws.id}
                                value={ws.id}
                                className="focus:bg-white/10 focus:text-white cursor-pointer data-[state=checked]:bg-white/10 data-[state=checked]:text-sky-400"
                            >
                                {ws.name}
                            </SelectItem>
                        ))
                    )}
                </SelectGroup>
            </SelectContent>
        </Select>
    );
}