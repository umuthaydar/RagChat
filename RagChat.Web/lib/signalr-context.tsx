'use client';

import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { HubConnection, HubConnectionBuilder, LogLevel, HubConnectionState } from '@microsoft/signalr';
import { useAuthStore } from '@/store/use-auth-store';

const BASE_URL = (process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5001').replace(/\/api\/?$/, '');

interface SignalRContextType {
    chatConnection: HubConnection | null;
    notificationConnection: HubConnection | null;
    joinChatSession: (sessionId: string) => Promise<void>;
    leaveChatSession: (sessionId: string) => Promise<void>;
    isChatConnected: boolean;
}

const SignalRContext = createContext<SignalRContextType | null>(null);

export const useSignalR = () => {
    const context = useContext(SignalRContext);
    if (!context) throw new Error('useSignalR must be used within a SignalRProvider');
    return context;
};

export const SignalRProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const accessToken = useAuthStore((state) => state.accessToken);
    const [chatConnection, setChatConnection] = useState<HubConnection | null>(null);
    const [notificationConnection, setNotifConnection] = useState<HubConnection | null>(null);
    const [isChatConnected, setIsChatConnected] = useState(false);

    useEffect(() => {
        if (!accessToken) return;

        const connection = new HubConnectionBuilder()
            .withUrl(`${BASE_URL}/notificationHub`, {
                accessTokenFactory: () => accessToken,
            })
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Warning)
            .build();

        connection.start()
            .then(() => {
                console.log('🔔 Notification Hub Connected');
                setNotifConnection(connection);
            })
            .catch(err => console.error('Notification Hub Error:', err));

        return () => {
            connection.stop();
        };
    }, [accessToken]);

    useEffect(() => {
        if (!accessToken) return;

        const connection = new HubConnectionBuilder()
            .withUrl(`${BASE_URL}/chatHub`, {
                accessTokenFactory: () => accessToken,
            })
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Warning)
            .build();

        connection.start()
            .then(() => {
                console.log('💬 Chat Hub Connected');
                setChatConnection(connection);
                setIsChatConnected(true);
            })
            .catch(err => console.error('Chat Hub Error:', err));

        connection.onclose(() => setIsChatConnected(false));
        connection.onreconnected(() => setIsChatConnected(true));

        return () => {
            connection.stop();
        };
    }, [accessToken]);

    const joinChatSession = useCallback(async (sessionId: string) => {
        if (!chatConnection) return;
        
        if (chatConnection.state !== HubConnectionState.Connected) {
            console.warn("Socket not connected yet, waiting...");
            return; 
        }

        try {
            await chatConnection.invoke('JoinSession', sessionId);
            console.log('Joined session:', sessionId);
        } catch (err) {
            console.error('JoinSession failed:', err);
            throw err;
        }
    }, [chatConnection]);

    const leaveChatSession = useCallback(async (sessionId: string) => {
        if (chatConnection?.state === HubConnectionState.Connected) {
            try {
                await chatConnection.invoke('LeaveSession', sessionId);
            } catch (err) {
                console.error('LeaveSession failed:', err);
            }
        }
    }, [chatConnection]);

    return (
        <SignalRContext.Provider value={{
            chatConnection,
            notificationConnection,
            joinChatSession,
            leaveChatSession,
            isChatConnected
        }}>
            {children}
        </SignalRContext.Provider>
    );
};