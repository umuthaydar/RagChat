import { useState } from "react";
import { cn } from "@/lib/utils";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { User, Bot, Copy, Check, FileText } from "lucide-react";
import { Message } from "../types/message";
import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import { Button } from "@/components/ui/button";
import { toast } from "sonner";

interface ChatBubbleProps {
  message: Message;
}

export const ChatBubble = ({ message }: ChatBubbleProps) => {
  const isUser = message.sender === "User";
  const isAiThinking = !isUser && !message.content;
  const [isCopied, setIsCopied] = useState(false);

  const handleCopy = () => {
    navigator.clipboard.writeText(message.content);
    setIsCopied(true);
    toast.success("Message copied");
    setTimeout(() => setIsCopied(false), 2000);
  };

  return (
    <div className={cn(
      "flex w-full mb-6 animate-in fade-in slide-in-from-bottom-2 duration-300 group",
      isUser ? "justify-end" : "justify-start"
    )}>
      <div className={cn(
        "flex max-w-[90%] md:max-w-[80%] gap-3",
        isUser ? "flex-row-reverse" : "flex-row"
      )}>
        <Avatar className="h-8 w-8 mt-1 shrink-0">
          {isUser ? (
            <AvatarFallback className="bg-primary text-primary-foreground">
              <User size={16} />
            </AvatarFallback>
          ) : (
            <AvatarFallback className="bg-emerald-600 text-white">
              <Bot size={16} />
            </AvatarFallback>
          )}
        </Avatar>

        <div className={cn(
          "relative p-4 rounded-2xl text-sm shadow-sm overflow-hidden min-h-[40px]",
          isUser
            ? "bg-primary text-primary-foreground rounded-tr-none"
            : "bg-white border border-gray-100 text-gray-800 rounded-tl-none"
        )}>
          {isUser ? (
            <p className="whitespace-pre-wrap leading-relaxed">{message.content}</p>
          ) : (
            <>
              {isAiThinking ? (
                <div className="flex items-center gap-1 h-5">
                  <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce [animation-delay:-0.3s]" />
                  <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce [animation-delay:-0.15s]" />
                  <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce" />
                </div>
              ) : (
                <div className="prose prose-sm max-w-none dark:prose-invert prose-p:leading-relaxed prose-pre:bg-gray-800 prose-pre:text-gray-100 prose-a:text-blue-600">
                  <ReactMarkdown remarkPlugins={[remarkGfm]}>
                    {message.content}
                  </ReactMarkdown>
                </div>
              )}

              {!isUser && message.citations && message.citations.length > 0 && (
                <div className="mt-4 pt-3 border-t border-gray-100">
                  <p className="text-[11px] font-semibold text-gray-500 mb-2 flex items-center gap-1 uppercase tracking-wider">
                    <FileText className="h-3 w-3" /> Sources
                  </p>
                  <div className="flex flex-wrap gap-2">
                    {message.citations.map((citation, index) => (
                      <div 
                        key={`${citation.documentId}-${index}`}
                        className="flex items-center gap-1.5 bg-gray-50 border border-gray-200 rounded-md px-2 py-1.5 max-w-full hover:bg-gray-100 transition-colors cursor-default"
                        title={citation.documentTitle}
                      >
                        <FileText className="h-3.5 w-3.5 text-violet-500 shrink-0" />
                        <span className="text-xs text-gray-700 truncate max-w-[200px] font-medium">
                          {citation.documentTitle}
                        </span>
                        {citation.pageNumber && (
                          <span className="text-[10px] text-gray-500 bg-gray-200/50 px-1.5 py-0.5 rounded ml-1">
                            p.{citation.pageNumber}
                          </span>
                        )}
                      </div>
                    ))}
                  </div>
                </div>
              )}
              
              {!isAiThinking && (
                <div className="absolute top-2 right-2 opacity-0 group-hover:opacity-100 transition-opacity">
                   <Button 
                     variant="ghost" 
                     size="icon" 
                     className="h-6 w-6 text-gray-400 hover:text-gray-600 hover:bg-gray-100"
                     onClick={handleCopy}
                   >
                     {isCopied ? <Check className="h-3 w-3 text-green-500" /> : <Copy className="h-3 w-3" />}
                   </Button>
                </div>
              )}
            </>
          )}

          {!isAiThinking && (
            <span className={cn(
              "text-[10px] mt-2 block opacity-70 select-none text-right",
              isUser ? "text-primary-foreground" : "text-gray-400"
            )}>
              {new Date(message.createdAt).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
            </span>
          )}
        </div>
      </div>
    </div>
  );
};