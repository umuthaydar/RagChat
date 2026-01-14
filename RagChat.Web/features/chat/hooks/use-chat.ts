import { useState, useEffect, useRef, useCallback } from "react";
import { useRouter } from "next/navigation";
import { useAuthStore } from "@/store/use-auth-store";
import { chatService } from "@/features/chat/api/chat-service";
import { Message, MessageRole } from "@/features/chat/types/message";
import { toast } from "sonner";
import { useSignalR } from "@/lib/signalr-context";
import { ChatMessageDto, CitationDto } from "@/types/api-types";
import { v4 as uuidv4 } from 'uuid';
import { useQueryClient } from "@tanstack/react-query";

const WELCOME_MESSAGE: Message = {
  id: "welcome",
  sender: "Assistant" as MessageRole,
  content: "Hello! I am ready to answer your questions about your documents.",
  createdAt: new Date(),
  citations: []
};

export const useChat = (urlSessionId?: string) => {
  const router = useRouter();
  const { activeWorkspace } = useAuthStore();

  const { chatConnection, joinChatSession, leaveChatSession, isChatConnected } = useSignalR();

  const queryClient = useQueryClient();

  const [messages, setMessages] = useState<Message[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [isHistoryLoading, setIsHistoryLoading] = useState(false);

  const streamingMessageIdRef = useRef<string | null>(null);
  const currentSessionIdRef = useRef<string | null>(urlSessionId || null);

  const incomingBufferRef = useRef<string>("");
  const flushIntervalRef = useRef<NodeJS.Timeout | null>(null);

  useEffect(() => {
    currentSessionIdRef.current = urlSessionId || null;

    if (urlSessionId) {
      fetchHistory(urlSessionId);
    } else {
      setMessages([WELCOME_MESSAGE]);
      setIsHistoryLoading(false);
    }

    return () => {
      if (urlSessionId && isChatConnected) {
        leaveChatSession(urlSessionId);
      }
    };
  }, [urlSessionId, activeWorkspace?.id]);

  useEffect(() => {
    const sessionId = currentSessionIdRef.current;

    if (sessionId && isChatConnected) {
      console.log("🔄 Auto-joining chat session:", sessionId);
      joinChatSession(sessionId).catch(err => console.error("Auto-join failed:", err));
    }
  }, [isChatConnected, joinChatSession]);

  const fetchHistory = async (sessId: string) => {
    setIsHistoryLoading(true);
    try {
      const result = await chatService.getSessionMessages(sessId);

      if (result && Array.isArray(result.items)) {
        const uiMessages: Message[] = result.items.map((dto: ChatMessageDto) => {
          const isUser = dto.sender === "User";

          return {
            id: dto.id,
            content: dto.content,
            createdAt: new Date(dto.createdAt),
            sender: (isUser ? "User" : "Assistant") as MessageRole,
            citations: dto.citations ? dto.citations.map((c: CitationDto) => ({
              documentId: c.documentId,
              documentTitle: c.documentTitle,
              pageNumber: c.pageNumber
            })) : []
          };
        });

        setMessages(uiMessages.length > 0 ? uiMessages : [WELCOME_MESSAGE]);
      }
    } catch (error) {
      console.error(error);
      toast.error("Failed to load history");
    } finally {
      setIsHistoryLoading(false);
    }
  };

  useEffect(() => {
    if (!chatConnection) return;

    const startFlushing = () => {
      if (flushIntervalRef.current) return;
      flushIntervalRef.current = setInterval(() => {
        if (incomingBufferRef.current.length > 0) {
          const chunkToAppend = incomingBufferRef.current;
          incomingBufferRef.current = "";

          setMessages((prev) => {
            const targetId = streamingMessageIdRef.current;
            if (!targetId) return prev;
            return prev.map((msg) =>
              msg.id === targetId ? { ...msg, content: msg.content + chunkToAppend } : msg
            );
          });
        }
      }, 50);
    };

    const stopFlushing = () => {
      if (flushIntervalRef.current) {
        clearInterval(flushIntervalRef.current);
        flushIntervalRef.current = null;
      }
      if (incomingBufferRef.current.length > 0) {
        const chunkToAppend = incomingBufferRef.current;
        incomingBufferRef.current = "";
        setMessages((prev) => {
          const targetId = streamingMessageIdRef.current;
          if (!targetId) return prev;
          return prev.map((msg) =>
            msg.id === targetId ? { ...msg, content: msg.content + chunkToAppend } : msg
          );
        });
      }
    };

    const handleReceiveChunk = (chunk: string) => {
      incomingBufferRef.current += chunk;
      startFlushing();
    };

    const handleReceiveStreamFinished = (fullMessage: ChatMessageDto) => {
      stopFlushing();

      setMessages((prev) => {
        const targetId = streamingMessageIdRef.current;

        if (targetId) {
          return prev.map((msg) => {
            if (msg.id === targetId) {
              return {
                ...msg,
                id: fullMessage.id,
                content: fullMessage.content,
                citations: fullMessage.citations || [],
                createdAt: new Date(fullMessage.createdAt)
              };
            }
            return msg;
          });
        }
        return prev;
      });

      streamingMessageIdRef.current = null;
      setIsLoading(false);
    };

    const handleReceiveCitations = (citations: CitationDto[]) => {
      setMessages((prev) => {
        const targetId = streamingMessageIdRef.current;

        if (targetId) {
          return prev.map((msg) => {
            if (msg.id === targetId) {
              return {
                ...msg,
                citations: citations
              };
            }
            return msg;
          });
        }
        return prev;
      });
    };

    const handleError = (err: string) => {
      stopFlushing();
      toast.error(err);
      setIsLoading(false);
      streamingMessageIdRef.current = null;
    };

    chatConnection.on("ReceiveMessageChunk", handleReceiveChunk);
    chatConnection.on("ReceiveStreamFinished", handleReceiveStreamFinished);
    chatConnection.on("ReceiveCitations", handleReceiveCitations);
    chatConnection.on("ErrorMessage", handleError);

    return () => {
      stopFlushing();
      chatConnection.off("ReceiveMessageChunk", handleReceiveChunk);
      chatConnection.off("ReceiveStreamFinished", handleReceiveStreamFinished);
      chatConnection.off("ReceiveCitations", handleReceiveCitations);
      chatConnection.off("ErrorMessage", handleError);
    };
  }, [chatConnection]);

  const sendMessage = useCallback(async (content: string) => {
    if (!content.trim() || !activeWorkspace) return;

    if (!isChatConnected) {
      toast.warning("Bağlantı kuruluyor, lütfen bekleyin...");
      return;
    }

    let sessionIdToUse: string | null = currentSessionIdRef.current;

    if (!sessionIdToUse) {
      setIsLoading(true);
      try {
        const newSessionId = await chatService.createSession({
          workspaceId: activeWorkspace.id,
          title: content.slice(0, 30)
        });

        sessionIdToUse = newSessionId;
        currentSessionIdRef.current = sessionIdToUse;

        window.history.replaceState(null, "", `/dashboard/chat/${sessionIdToUse}`);

        try {
          await joinChatSession(sessionIdToUse!);
        } catch (socketErr) {
          console.error("Critical: Could not join new session room", socketErr);
          toast.error("Sohbet odasına bağlanılamadı.");
          setIsLoading(false);
          return;
        }

        await queryClient.invalidateQueries({ queryKey: ['chat-sessions'] });

      } catch (e) {
        console.error(e);
        toast.error("Failed to start chat");
        setIsLoading(false);
        return;
      }
    }

    const userMsgId = uuidv4();
    const botMsgId = uuidv4();
    streamingMessageIdRef.current = botMsgId;
    incomingBufferRef.current = "";

    const userMessage: Message = {
      id: userMsgId,
      content,
      createdAt: new Date(),
      sender: "User" as MessageRole
    };

    const botMessage: Message = {
      id: botMsgId,
      content: "",
      createdAt: new Date(),
      sender: "Assistant" as MessageRole,
      citations: []
    };

    setMessages((prev) => {
      const isWelcome = prev.length === 1 && prev[0].id === 'welcome';
      return isWelcome ? [userMessage, botMessage] : [...prev, userMessage, botMessage];
    });

    setIsLoading(true);

    try {
      await chatService.sendMessage({
        sessionId: sessionIdToUse!,
        message: content
      });
    } catch (error) {
      console.error("Message trigger error:", error);
      toast.error("Failed to send message");
      setIsLoading(false);
      streamingMessageIdRef.current = null;
      setMessages(prev => prev.filter(m => m.id !== botMsgId));
    }
  }, [activeWorkspace, joinChatSession, isChatConnected, queryClient]);

  return { messages, isLoading, isHistoryLoading, sendMessage, sessionId: currentSessionIdRef.current };
};