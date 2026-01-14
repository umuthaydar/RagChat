"use client";

import { useState } from "react";
import { Bell, CheckCheck } from "lucide-react";
import { formatDistanceToNow } from "date-fns";
import { enUS } from "date-fns/locale";

import {
    Popover,
    PopoverContent,
    PopoverTrigger,
} from "@/components/ui/popover";
import { Button } from "@/components/ui/button";
import { ScrollArea } from "@/components/ui/scroll-area";
import { Badge } from "@/components/ui/badge";

import { useNotificationStore } from "@/store/use-notification-store";
import { cn } from "@/lib/utils";
import { NotificationType } from "@/types/api-types";

export function NotificationBell() {
    const [open, setOpen] = useState(false);
    const {
        notifications,
        unreadCount,
        markAsRead,
        markAllAsRead,
    } = useNotificationStore();

    const handleNotificationClick = async (id: string, isRead: boolean) => {
        if (!isRead) {
            await markAsRead(id);
        }
    };

    const getIconColor = (type: NotificationType) => {
        switch (type) {
            case NotificationType.Success:
                return "text-green-600";
            case NotificationType.Error:
                return "text-red-600";
            case NotificationType.Warning:
                return "text-amber-600";
            default:
                return "text-blue-600";
        }
    };

    return (
        <Popover open={open} onOpenChange={setOpen}>
            <PopoverTrigger asChild>
                <Button variant="ghost" size="icon" className="relative text-gray-400 hover:text-white hover:bg-white/10">
                    <Bell className="h-5 w-5" />
                    {unreadCount > 0 && (
                        <Badge
                            variant="destructive"
                            className="absolute -top-1 -right-1 h-4 w-4 flex items-center justify-center rounded-full p-0 text-[10px] border-2 border-[#111827]"
                        >
                            {unreadCount > 99 ? '99+' : unreadCount}
                        </Badge>
                    )}
                </Button>
            </PopoverTrigger>
            <PopoverContent className="w-80 p-0 shadow-xl border-gray-200" align="end">
                <div className="flex items-center justify-between p-4 border-b bg-gray-50/50">
                    <h4 className="font-semibold text-sm text-gray-900">Notifications</h4>
                    {unreadCount > 0 && (
                        <Button
                            variant="ghost"
                            size="sm"
                            className="text-xs h-auto p-0 text-blue-600 hover:text-blue-700 hover:bg-transparent flex items-center gap-1"
                            onClick={() => markAllAsRead()}
                        >
                            <CheckCheck className="h-3 w-3" />
                            Mark all read
                        </Button>
                    )}
                </div>
                <ScrollArea className="h-[300px]">
                    {notifications.length === 0 ? (
                        <div className="flex flex-col items-center justify-center h-full p-4 text-center text-gray-500 gap-3 min-h-[200px]">
                            <div className="p-3 bg-gray-100 rounded-full">
                                <Bell className="h-6 w-6 text-gray-400" />
                            </div>
                            <div>
                                <p className="text-sm font-medium text-gray-900">No notifications</p>
                                <p className="text-xs text-gray-500 mt-1">
                                    We'll notify you when something arrives.
                                </p>
                            </div>
                        </div>
                    ) : (
                        <div className="flex flex-col">
                            {notifications.map((notification) => (
                                <button
                                    key={notification.id}
                                    className={cn(
                                        "flex flex-col items-start gap-1 p-4 text-left border-b last:border-0 hover:bg-gray-50 transition-colors w-full",
                                        !notification.isRead ? "bg-blue-50/60" : "bg-white"
                                    )}
                                    onClick={() => handleNotificationClick(notification.id, notification.isRead)}
                                >
                                    <div className="flex items-start justify-between w-full gap-2">
                                        <span className={cn("font-medium text-sm line-clamp-1", getIconColor(notification.type))}>
                                            {notification.title}
                                        </span>
                                        {!notification.isRead && (
                                            <span className="h-2 w-2 rounded-full bg-blue-600 mt-1.5 flex-shrink-0 animate-pulse" />
                                        )}
                                    </div>
                                    <p className="text-xs text-gray-600 line-clamp-2 leading-relaxed">
                                        {notification.message}
                                    </p>
                                    <span className="text-[10px] text-gray-400 mt-1.5 font-medium">
                                        {formatDistanceToNow(new Date(notification.createdAt), {
                                            addSuffix: true,
                                            locale: enUS,
                                        })}
                                    </span>
                                </button>
                            ))}
                        </div>
                    )}
                </ScrollArea>
            </PopoverContent>
        </Popover>
    );
}