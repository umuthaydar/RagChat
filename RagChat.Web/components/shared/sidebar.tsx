"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { cn } from "@/lib/utils";
import {
  MessageSquare,
  FileText,
  Settings,
  LayoutDashboard,
  LogOut,
  Plus,
  MessageCircle,
  Trash2,
  Loader2,
  Pencil,
  Check,
  X
} from "lucide-react";
import { useAuthStore, useUserSystemRole } from "@/store/use-auth-store";
import { WorkspaceSelector } from "@/features/workspaces/components/workspace-selector";
import { APP_ROUTES } from "@/lib/routes";
import { LucideIcon } from "lucide-react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { chatService } from "@/features/chat/api/chat-service";
import { toast } from "sonner";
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
import { ChatSessionDto } from "@/types/api-types";

interface Route {
  label: string;
  icon: LucideIcon;
  href: string;
  color: string;
  children?: {
    label: string;
    href: string;
  }[];
}

const routes: Route[] = [
  {
    label: "Chat",
    icon: MessageSquare,
    href: APP_ROUTES.DASHBOARD.CHAT,
    color: "text-sky-500",
  },
  {
    label: "Documents",
    icon: FileText,
    href: APP_ROUTES.DASHBOARD.DOCUMENTS,
    color: "text-violet-500",
  },
  {
    label: "Settings",
    icon: Settings,
    href: APP_ROUTES.DASHBOARD.SETTINGS.ROOT,
    color: "text-gray-500",
    children: [
      { label: "Workspaces", href: APP_ROUTES.DASHBOARD.SETTINGS.WORKSPACES },
      { label: "Users", href: APP_ROUTES.DASHBOARD.SETTINGS.USERS }
    ]
  },
];

const SidebarSessionItem = ({
  session,
  isActive,
  onDelete
}: {
  session: ChatSessionDto,
  isActive: boolean,
  onDelete: (id: string) => void
}) => {
  const queryClient = useQueryClient();
  const [isEditing, setIsEditing] = useState(false);
  const [title, setTitle] = useState(session.title || "");

  useEffect(() => {
    setTitle(session.title || "");
  }, [session.title]);

  const renameMutation = useMutation({
    mutationFn: async (newTitle: string) => {
      await chatService.renameSession({
        sessionId: session.id,
        title: newTitle
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['chat-sessions'] });
      toast.success("Title updated");
      setIsEditing(false);
    },
    onError: () => toast.error("Update failed")
  });

  const handleSave = (e: React.MouseEvent | React.FormEvent) => {
    e.preventDefault();
    e.stopPropagation();
    if (title.trim()) {
      renameMutation.mutate(title);
    } else {
      setIsEditing(false);
      setTitle(session.title || "");
    }
  };

  const handleCancel = (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setIsEditing(false);
    setTitle(session.title || "");
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') handleSave(e);
    if (e.key === 'Escape') handleCancel(e as any);
  };

  if (isEditing) {
    return (
      <div className={cn(
        "flex items-center justify-between text-sm px-3 py-2 rounded-md mx-2 bg-white/10 border border-blue-500/50"
      )}>
        <input
          autoFocus
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          onKeyDown={handleKeyDown}
          onClick={(e) => e.stopPropagation()}
          className="bg-transparent border-none text-white text-sm focus:ring-0 focus:outline-none w-full min-w-0"
        />
        <div className="flex items-center gap-1 shrink-0 ml-2">
          <button
            onClick={handleSave}
            className="p-1 hover:bg-green-500/20 rounded text-green-400 transition-colors"
          >
            <Check className="h-3 w-3" />
          </button>
          <button
            onClick={handleCancel}
            className="p-1 hover:bg-red-500/20 rounded text-red-400 transition-colors"
          >
            <X className="h-3 w-3" />
          </button>
        </div>
      </div>
    );
  }

  return (
    <div
      className={cn(
        "group flex items-center justify-between text-sm px-3 py-2 rounded-md transition mx-2",
        isActive
          ? "bg-white/10 text-white font-medium"
          : "text-zinc-400 hover:text-white hover:bg-white/5"
      )}
    >
      <Link
        href={`${APP_ROUTES.DASHBOARD.CHAT}/${session.id}`}
        className="flex items-center gap-2 overflow-hidden flex-1 cursor-pointer"
        title={session.title || "Untitled Chat"}
      >
        <MessageCircle className="h-4 w-4 shrink-0" />
        <span className="truncate max-w-[120px]">
          {session.title || "Untitled Chat"}
        </span>
      </Link>

      <div className="flex items-center gap-1 opacity-0 group-hover:opacity-100 transition-opacity">
        <button
          onClick={(e) => {
            e.preventDefault();
            e.stopPropagation();
            setIsEditing(true);
          }}
          className="p-1 hover:bg-blue-500/20 rounded text-blue-400 transition-colors"
          title="Rename"
        >
          <Pencil className="h-3 w-3" />
        </button>

        <AlertDialog>
          <AlertDialogTrigger asChild>
            <div
              role="button"
              className="p-1 hover:bg-red-500/20 rounded text-red-400 transition-colors cursor-pointer"
              title="Delete"
            >
              <Trash2 className="h-3 w-3" />
            </div>
          </AlertDialogTrigger>
          <AlertDialogContent className="z-[100] bg-[#1f2937] border-gray-700 text-white">
            <AlertDialogHeader>
              <AlertDialogTitle>Do you want to delete this chat?</AlertDialogTitle>
              <AlertDialogDescription className="text-gray-400">
                This action cannot be undone.
              </AlertDialogDescription>
            </AlertDialogHeader>
            <AlertDialogFooter>
              <AlertDialogCancel className="bg-transparent border-gray-600 hover:bg-gray-800 text-white hover:text-white">Cancel</AlertDialogCancel>
              <AlertDialogAction
                onClick={(e) => {
                  e.stopPropagation();
                  onDelete(session.id);
                }}
                className="bg-red-600 hover:bg-red-700 text-white border-0"
              >
                Delete
              </AlertDialogAction>
            </AlertDialogFooter>
          </AlertDialogContent>
        </AlertDialog>
      </div>
    </div>
  );
};

export const Sidebar = () => {
  const pathname = usePathname();
  const router = useRouter();
  const queryClient = useQueryClient();

  const { logout, activeWorkspace } = useAuthStore();
  const userSystemRole = useUserSystemRole();

  const { data: sessionResult, isLoading: isSessionsLoading } = useQuery({
    queryKey: ['chat-sessions', activeWorkspace?.id],
    queryFn: () => chatService.getWorkspaceSessions(activeWorkspace!.id, { pageNumber: 1, pageSize: 20 }),
    enabled: !!activeWorkspace?.id,
  });

  const sessions = sessionResult?.items || [];

  const deleteSessionMutation = useMutation({
    mutationFn: (sessionId: string) => chatService.deleteSession(sessionId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['chat-sessions', activeWorkspace?.id] });
      toast.success("Chat deleted");
      if (pathname.includes("/chat/")) {
        router.push(APP_ROUTES.DASHBOARD.CHAT);
      }
    },
    onError: () => toast.error("Failed to delete chat")
  });

  const handleLogout = () => {
    logout();
    router.push(APP_ROUTES.LOGIN);
  };

  return (
    <div className="space-y-4 py-4 flex flex-col h-full bg-[#111827] text-white border-r border-white/10">
      <div className="px-3 py-2 flex-1 flex flex-col min-h-0">

        <Link href={APP_ROUTES.DASHBOARD.ROOT} className="flex items-center pl-3 mb-8 hover:opacity-80 transition shrink-0">
          <div className="relative w-8 h-8 mr-4">
            <LayoutDashboard className="w-8 h-8 text-sky-500" />
          </div>
          <h1 className="text-2xl font-bold bg-gradient-to-r from-sky-400 to-violet-500 text-transparent bg-clip-text">
            RAG Chat
          </h1>
        </Link>

        <div className="px-3 mb-6 shrink-0">
          <label className="text-xs text-zinc-500 font-bold uppercase mb-2 block px-1">
            Workspace
          </label>
          <WorkspaceSelector />
        </div>

        <div className="space-y-1 overflow-y-auto custom-scrollbar flex-1 pr-2">
          {routes.map((route) => {
            if (route.label === "Settings" && userSystemRole !== "SystemAdmin") {
              return null;
            }

            const isChatRoute = route.label === "Chat";
            const isRouteActive = pathname === route.href || pathname.startsWith(`${route.href}/`);
            const hasChildren = route.children && route.children.length > 0;
            const isExpanded = hasChildren && pathname.startsWith(route.href);

            return (
              <div key={route.href} className="mb-1">
                <Link
                  href={isChatRoute ? APP_ROUTES.DASHBOARD.CHAT : (hasChildren ? (route.children?.[0]?.href || route.href) : route.href)}
                  className={cn(
                    "text-sm group flex p-3 w-full justify-start font-medium cursor-pointer hover:text-white hover:bg-white/10 rounded-lg transition relative",
                    isRouteActive && !isChatRoute ? "text-white bg-white/10" : "text-zinc-400"
                  )}
                >
                  <div className="flex items-center flex-1">
                    <route.icon className={cn("h-5 w-5 mr-3 transition-colors", route.color, !isRouteActive && "text-zinc-500 group-hover:text-white")} />
                    {route.label === "Chat" ? "New Chat" : route.label}
                  </div>
                  {isChatRoute && (
                    <Plus className="h-4 w-4 text-zinc-500 group-hover:text-white" />
                  )}
                </Link>

                {isChatRoute && activeWorkspace && (
                  <div className="mt-2 space-y-1">
                    <label className="text-xs text-zinc-500 font-bold uppercase px-3 mt-4 mb-2 block">
                      Recent Chats
                    </label>

                    {isSessionsLoading ? (
                      <div className="px-3 py-2 text-zinc-500 text-xs flex items-center gap-2">
                        <Loader2 className="h-3 w-3 animate-spin" /> Loading...
                      </div>
                    ) : sessions.length === 0 ? (
                      <div className="px-3 py-2 text-zinc-600 text-xs italic">
                        No chats yet.
                      </div>
                    ) : (
                      <div className="space-y-0.5">
                        {sessions.map((session) => (
                          <SidebarSessionItem
                            key={session.id}
                            session={session}
                            isActive={pathname === `${APP_ROUTES.DASHBOARD.CHAT}/${session.id}`}
                            onDelete={(id) => deleteSessionMutation.mutate(id)}
                          />
                        ))}
                      </div>
                    )}
                  </div>
                )}

                {isExpanded && !isChatRoute && (
                  <div className="ml-9 mt-1 space-y-1 border-l-2 border-white/10 pl-2">
                    {route.children?.map((child) => {
                      const isChildActive = pathname === child.href;
                      return (
                        <Link
                          key={child.href}
                          href={child.href}
                          className={cn(
                            "block text-sm p-2 rounded-md transition hover:text-white hover:bg-white/5",
                            isChildActive ? "text-white bg-white/5 font-medium" : "text-zinc-400"
                          )}
                        >
                          {child.label}
                        </Link>
                      )
                    })}
                  </div>
                )}
              </div>
            );
          })}
        </div>
      </div>

      <div className="px-3 py-2 border-t border-white/10 pt-4 shrink-0">
        <button
          onClick={handleLogout}
          className="text-sm group flex p-3 w-full justify-start font-medium cursor-pointer text-zinc-400 hover:text-red-400 hover:bg-red-500/10 rounded-lg transition"
        >
          <div className="flex items-center flex-1">
            <LogOut className="h-5 w-5 mr-3" />
            Log Out
          </div>
        </button>
      </div>
    </div>
  );
};