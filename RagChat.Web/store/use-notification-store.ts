import { create } from 'zustand';
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { NotificationDto } from '@/types/api-types';
import { notificationService } from '@/features/notifications/api/notification-service';

interface NotificationState {
    notifications: NotificationDto[];
    unreadCount: number;
    connection: HubConnection | null;
    isConnected: boolean;
    isInitialized: boolean;

    connect: (accessToken: string) => Promise<void>;
    disconnect: () => void;

    fetchNotifications: () => Promise<void>;
    markAsRead: (id: string) => Promise<void>;
    markAllAsRead: () => Promise<void>;
    addNotification: (notification: NotificationDto) => void;
    clearNotifications: () => void;
}

const getHubUrl = () => {
    const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5001/api';
    const baseUrl = apiUrl.endsWith('/api') ? apiUrl.replace('/api', '') : apiUrl;
    return `${baseUrl.replace(/\/$/, '')}/notificationHub`;
};

export const useNotificationStore = create<NotificationState>((set, get) => ({
    notifications: [],
    unreadCount: 0,
    connection: null,
    isConnected: false,
    isInitialized: false,

    connect: async (accessToken: string) => {
        const { connection, isConnected } = get();

        if (connection?.state === HubConnectionState.Connected || isConnected) {
            return;
        }

        if (connection) {
            await connection.stop();
        }

        const HUB_URL = getHubUrl();

        const newConnection = new HubConnectionBuilder()
            .withUrl(HUB_URL, {
                accessTokenFactory: () => accessToken,
                withCredentials: true
            })
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Warning)
            .build();

        try {
            await newConnection.start();

            set({ connection: newConnection, isConnected: true });

            await get().fetchNotifications();

        } catch (err) {
            console.error('SignalR Connection Error:', err);
            set({ isConnected: false });
        }
    },

    disconnect: () => {
        const { connection } = get();
        if (connection) {
            connection.stop();
        }
        set({ connection: null, isConnected: false, isInitialized: false });
    },

    fetchNotifications: async () => {
        try {
            const result = await notificationService.getNotifications({
                pageNumber: 1,
                pageSize: 50
            });

            const unreadCount = result.items.filter(n => !n.isRead).length;

            set({
                notifications: result.items,
                unreadCount: unreadCount,
                isInitialized: true
            });
        } catch (error) {
            console.error('Failed to load notifications:', error);
        }
    },

    addNotification: (notification) => {
        set((state) => ({
            notifications: [notification, ...state.notifications],
            unreadCount: !notification.isRead ? state.unreadCount + 1 : state.unreadCount
        }));
    },

    markAsRead: async (id) => {
        set((state) => {
            const targetNotification = state.notifications.find(n => n.id === id);

            if (!targetNotification || targetNotification.isRead) return state;

            return {
                notifications: state.notifications.map(n =>
                    n.id === id ? { ...n, isRead: true } : n
                ),
                unreadCount: Math.max(0, state.unreadCount - 1)
            };
        });

        try {
            await notificationService.markAsRead(id);
        } catch (error) {
            console.error("Failed to mark notification as read:", error);
        }
    },

    markAllAsRead: async () => {
        set((state) => ({
            notifications: state.notifications.map(n => ({ ...n, isRead: true })),
            unreadCount: 0
        }));

        try {
            await notificationService.markAllAsRead();
        } catch (error) {
            console.error("Failed to mark all as read:", error);
        }
    },

    clearNotifications: () => {
        set({ notifications: [], unreadCount: 0, isInitialized: false });
    }
}));