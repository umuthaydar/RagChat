using RagChat.Domain.Entities;

namespace RagChat.Application.Models;

public record ChatMessageDto(
    Guid Id,
    string Sender,
    string Content,
    DateTimeOffset CreatedAt,
    ICollection<Citation> Citations
);