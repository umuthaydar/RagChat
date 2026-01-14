"use client";

import { useState, KeyboardEvent, useRef } from "react";
import { SendHorizontal, Paperclip } from "lucide-react";
import { Button } from "@/components/ui/button";
import TextareaAutosize from 'react-textarea-autosize';
import { toast } from "sonner";

interface ChatInputProps {
  onSend: (message: string) => void;
  isLoading: boolean;
}

export const ChatInput = ({ onSend, isLoading }: ChatInputProps) => {
  const [input, setInput] = useState("");
  const textareaRef = useRef<HTMLTextAreaElement>(null);

  const handleSend = () => {
    if (!input.trim()) return;
    if (isLoading) return;

    onSend(input);
    setInput("");
    
    textareaRef.current?.focus();
  };

  const handleKeyDown = (e: KeyboardEvent<HTMLTextAreaElement>) => {
    if (e.nativeEvent.isComposing) return;

    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  const handleFileClick = () => {
    toast.info("File uploading feature will be added soon.");
  };

  return (
    <div className="p-4 bg-white border-t">
      <div className="relative flex items-end gap-2 max-w-4xl mx-auto bg-white">
        <Button 
            variant="ghost" 
            size="icon" 
            className="shrink-0 mb-1 text-gray-500 hover:text-primary"
            onClick={handleFileClick}
            disabled={isLoading}
        >
          <Paperclip className="h-5 w-5" />
        </Button>

        <div className="relative flex-1 bg-gray-50 border border-gray-200 rounded-2xl focus-within:ring-2 focus-within:ring-primary/20 focus-within:border-primary transition-all">
          <TextareaAutosize
            ref={textareaRef}
            placeholder={isLoading ? "AI writes the answer..." : "Ask questions about your documents..."}
            className="w-full bg-transparent border-none focus:ring-0 resize-none py-3 pl-4 pr-12 max-h-[200px] text-sm custom-scrollbar"
            minRows={1}
            value={input}
            onChange={(e) => setInput(e.target.value)}
            onKeyDown={handleKeyDown}
          />

          <Button
            size="icon"
            className="absolute right-1 bottom-1 h-8 w-8 rounded-xl transition-all"
            onClick={handleSend}
            disabled={!input.trim() || isLoading}
          >
            <SendHorizontal className="h-4 w-4" />
          </Button>
        </div>
      </div>

      <div className="text-center mt-2">
        <p className="text-[10px] text-gray-400">
          AI can provide inaccurate information. Please verify important information.
        </p>
      </div>
    </div>
  );
};