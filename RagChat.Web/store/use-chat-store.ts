import { create } from 'zustand';
import { Message } from '@/features/chat/types/message';

interface ChatState {
    messages: Message[];
    isGenerating: boolean;
    streamingMessageId: string | null;

    setMessages: (messages: Message[]) => void;
    addMessage: (message: Message) => void;
    updateMessageContent: (id: string, content: string) => void;
    setIsGenerating: (status: boolean) => void;
    setStreamingId: (id: string | null) => void;
    clearMessages: () => void;
}

export const useChatStore = create<ChatState>((set) => ({
    messages: [],
    isGenerating: false,
    streamingMessageId: null,

    setMessages: (messages) => set({ messages }),

    addMessage: (message) => set((state) => ({
        messages: [...state.messages, message]
    })),

    updateMessageContent: (id, chunk) => set((state) => ({
        messages: state.messages.map((msg) =>
            msg.id === id ? { ...msg, content: msg.content + chunk } : msg
        )
    })),

    setIsGenerating: (isGenerating) => set({ isGenerating }),
    setStreamingId: (streamingMessageId) => set({ streamingMessageId }),
    clearMessages: () => set({ messages: [], isGenerating: false, streamingMessageId: null })
}));