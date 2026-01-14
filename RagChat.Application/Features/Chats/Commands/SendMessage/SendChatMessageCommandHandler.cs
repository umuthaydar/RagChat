using System.Text;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Interfaces.Caching;
using RagChat.Application.Models;
using RagChat.Domain.Entities;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.Chats.Commands.SendMessage;

public class SendChatMessageCommandHandler : IRequestHandler<SendChatMessageCommand, Result<ChatMessageDto>>
{
    private readonly IReadRepository<ChatSession, Guid> _sessionReadRepository;
    private readonly IWriteRepository<ChatMessage, Guid> _messageWriteRepository;
    private readonly IReadRepository<ChatMessage, Guid> _messageReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILlmService _llmService;
    private readonly IVectorSearchService _vectorSearchService;
    private readonly IEmbeddingService _embeddingService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotifier _chatNotifier;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public SendChatMessageCommandHandler(
        IReadRepository<ChatSession, Guid> sessionReadRepository,
        IWriteRepository<ChatMessage, Guid> messageWriteRepository,
        IReadRepository<ChatMessage, Guid> messageReadRepository,
        IUnitOfWork unitOfWork,
        ILlmService llmService,
        IVectorSearchService vectorSearchService,
        IEmbeddingService embeddingService,
        ICurrentUserService currentUserService,
        IChatNotifier chatNotifier,
        IMapper mapper,
        ICacheService cacheService)
    {
        _sessionReadRepository = sessionReadRepository;
        _messageWriteRepository = messageWriteRepository;
        _messageReadRepository = messageReadRepository;
        _unitOfWork = unitOfWork;
        _llmService = llmService;
        _vectorSearchService = vectorSearchService;
        _embeddingService = embeddingService;
        _currentUserService = currentUserService;
        _chatNotifier = chatNotifier;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<Result<ChatMessageDto>> Handle(SendChatMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId is null) return Result<ChatMessageDto>.Failure(Error.Unauthorized());

        var session = await _sessionReadRepository.GetByIdAsync(request.SessionId, false, cancellationToken);
        if (session == null) return Result<ChatMessageDto>.Failure(Error.NotFound("ChatSession", request.SessionId));
        if (session.UserId != userId) return Result<ChatMessageDto>.Failure(Error.Forbidden("Access denied."));

        var embeddingTask = _embeddingService.GetEmbeddingAsync(request.Message);

        var historyMessages = await _messageReadRepository.Query()
            .Where(m => m.ChatSessionId == request.SessionId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(5)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(cancellationToken);

        var userMessage = new ChatMessage
        {
            ChatSessionId = request.SessionId,
            Sender = MessageSender.User,
            Content = request.Message,
            CreatedAt = DateTime.UtcNow
        };
        
        await _messageWriteRepository.AddAsync(userMessage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var queryEmbedding = await embeddingTask;

        bool isFirstMessage = historyMessages.Count == 0;
        
        var historyText = historyMessages.Any() 
            ? string.Join("\n", historyMessages.Select(m => $"{m.Sender}: {m.Content}")) 
            : "No previous messages.";

        var relevantChunks = await _vectorSearchService.SearchAsync(queryEmbedding, session.WorkspaceId, topK: 3);

        
        var contextText = relevantChunks.Any()
            ? string.Join("\n\n---\n", relevantChunks.Select(c => c.Content))
            : "No relevant documents found.";

        var finalPrompt = $@"
You are a helpful AI assistant for a corporate environment. You answer questions based ONLY on the provided context.

### INSTRUCTIONS:
1. **Source of Truth:** Answer the user's question using ONLY the information in the [CONTEXT] section below.
2. **Language:** Always answer in **TURKISH** (Türkçe), regardless of the input language.
3. **Uncertainty:** If the answer is not in the [CONTEXT], say exactly: ""Bu konuda dokümanlarda yeterli bilgi bulunamadı."" Do not make up an answer.
4. **Tone:** Professional, clear, and concise.
5. **History:** Use [CHAT HISTORY] to understand the flow of conversation if needed.

### CHAT HISTORY:
{historyText}

### CONTEXT:
{contextText}

### USER QUESTION:
{request.Message}

### YOUR ANSWER (in Turkish):
";

        var fullResponseBuilder = new StringBuilder();

        await foreach (var chunk in _llmService.StreamResponseAsync(finalPrompt))
        {
            fullResponseBuilder.Append(chunk);
            await _chatNotifier.SendChunkAsync(request.SessionId, chunk, cancellationToken);
        }

        var finalAiContent = fullResponseBuilder.ToString();

         var citationList = relevantChunks.Select(c => new Citation 
        {
            DocumentId = c.DocumentId,
            DocumentTitle = c.Document?.Title ?? "Unknown Document",
            PageNumber = c.Metadata.PageNumber > 0 ? c.Metadata.PageNumber.ToString() : null 
        })
        .DistinctBy(x => x.DocumentId)
        .ToList();

        await _chatNotifier.SendCitationsAsync(request.SessionId, citationList, cancellationToken);

        var aiMessage = new ChatMessage
        {
            ChatSessionId = request.SessionId,
            Sender = MessageSender.Assistant,
            Content = finalAiContent,
            CreatedAt = DateTime.UtcNow,
            Citations = citationList 
        };

        await _messageWriteRepository.AddAsync(aiMessage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        var aiMessageDto = _mapper.Map<ChatMessageDto>(aiMessage);

        await _chatNotifier.SendStreamFinishedAsync(request.SessionId, aiMessageDto, cancellationToken);

        if (isFirstMessage)
        {
            await _cacheService.RemoveByPrefixAsync($"chat_sessions_{session.WorkspaceId}_", cancellationToken);
        }

        return Result<ChatMessageDto>.Success(aiMessageDto);
    }
}