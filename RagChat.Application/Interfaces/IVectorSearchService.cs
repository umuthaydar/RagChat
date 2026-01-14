using RagChat.Domain.Entities;

namespace RagChat.Application.Interfaces;

public interface IVectorSearchService
{
    Task<List<DocumentChunk>> SearchAsync(float[] vector, Guid workspaceId, int topK = 5);
}
