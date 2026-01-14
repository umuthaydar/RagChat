'use client';

import React, { useState } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { SignalRProvider } from '@/lib/signalr-context';
import { Toaster } from 'sonner';
import { NotificationListener } from '@/components/NotificationListener';

export default function Providers({ children }: { children: React.ReactNode }) {
    const [queryClient] = useState(() => new QueryClient({
        defaultOptions: {
            queries: {
                staleTime: 60 * 1000,
                refetchOnWindowFocus: false,
            },
        },
    }));

    return (
        <QueryClientProvider client={queryClient}>
            <SignalRProvider>
                {children}
                <NotificationListener />
                <Toaster position="top-right" richColors closeButton />
            </SignalRProvider>
        </QueryClientProvider>
    );
}