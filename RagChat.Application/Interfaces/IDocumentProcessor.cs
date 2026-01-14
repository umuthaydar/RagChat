namespace RagChat.Application.Interfaces;

public interface IDocumentProcessor
{
    Task<bool> ProcessDocumentAsync(Guid documentId);
}
