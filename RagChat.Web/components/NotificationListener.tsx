'use client';

import { useEffect } from 'react';
import { useSignalR } from '@/lib/signalr-context';
import { toast } from 'sonner';
import { useQueryClient } from '@tanstack/react-query';
import { useNotificationStore } from '@/store/use-notification-store';
import { NotificationDto, NotificationType } from '@/types/api-types';

export function NotificationListener() {
    const { notificationConnection } = useSignalR();
    const queryClient = useQueryClient();

    const addNotification = useNotificationStore((state) => state.addNotification);

    useEffect(() => {
        if (!notificationConnection) return;

        const handleNotification = (data: NotificationDto) => {
            console.log('Canlı bildirim alındı:', data);

            addNotification(data);

            const toastOptions = {
                description: data.message,
                duration: 4000,
            };

            switch (data.type) {
                case NotificationType.Success:
                    toast.success(data.title, toastOptions);
                    break;
                case NotificationType.Error:
                    toast.error(data.title, toastOptions);
                    break;
                case NotificationType.Warning:
                    toast.warning(data.title, toastOptions);
                    break;
                case NotificationType.Info:
                default:
                    toast.info(data.title, toastOptions);
                    break;
            }

            if (data.relatedEntityType === 'Document' && data.type === NotificationType.Success) {
                queryClient.invalidateQueries({ queryKey: ['documents'] });
            }

            if (data.relatedEntityType === 'Chat' && data.relatedEntityId) {
                queryClient.invalidateQueries({ queryKey: ['chat-sessions'] });
            }
        };

        notificationConnection.on('ReceiveNotification', handleNotification);

        return () => {
            notificationConnection.off('ReceiveNotification', handleNotification);
        };
    }, [notificationConnection, queryClient, addNotification]);

    return null;
}