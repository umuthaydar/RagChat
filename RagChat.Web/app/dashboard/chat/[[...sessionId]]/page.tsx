"use client";

import { useEffect, useRef } from "react";
import { useParams } from "next/navigation";
import { useChat } from "@/features/chat/hooks/use-chat";
import { ChatBubble } from "@/features/chat/components/chat-bubble";
import { ChatInput } from "@/features/chat/components/chat-input";
import { Loader2 } from "lucide-react";

export default function ChatPage() {
  const params = useParams();
  
  const rawSessionId = params?.sessionId;
  const sessionId = Array.isArray(rawSessionId) ? rawSessionId[0] : rawSessionId;

  const { messages, isLoading, isHistoryLoading, sendMessage } = useChat(sessionId);

  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const behavior = isLoading ? "auto" : "smooth";
    messagesEndRef.current?.scrollIntoView({ behavior });
  }, [messages, isLoading]);

  return (
    <div className="flex flex-col h-[calc(100vh-4rem)] bg-white relative">

      <div className="flex-1 overflow-y-auto p-4 custom-scrollbar">
        {isHistoryLoading ? (
          <div className="h-full flex flex-col items-center justify-center text-gray-400">
            <Loader2 className="h-8 w-8 animate-spin mb-2" />
            <p>Geçmiş yükleniyor...</p>
          </div>
        ) : (
          <div className="max-w-4xl mx-auto space-y-6 pb-4">
            {messages.map((msg) => (
              <ChatBubble key={msg.id} message={msg} />
            ))}
            <div ref={messagesEndRef} className="h-1" />
          </div>
        )}
      </div>

      <div className="shrink-0 bg-white border-t">
        <ChatInput
          onSend={sendMessage}
          isLoading={isLoading || isHistoryLoading}
        />
      </div>
    </div>
  );
}