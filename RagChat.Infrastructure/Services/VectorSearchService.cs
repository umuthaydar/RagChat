using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
using RagChat.Application.Interfaces;
using RagChat.Domain.Entities;
using RagChat.Infrastructure.Persistence;

namespace RagChat.Infrastructure.Services;

public class VectorSearchService : IVectorSearchService
{
    private readonly RagChatDbContext _context;

    public VectorSearchService(RagChatDbContext context)
    {
        _context = context;
    }

    public async Task<List<DocumentChunk>> SearchAsync(float[] vector, Guid workspaceId, int topK = 5)
    {
        var inputVector = new Pgvector.Vector(vector);

        return await _context.DocumentChunks
            .Include(c => c.Document)
            .Where(c => c.Document.WorkspaceId == workspaceId)
            .OrderBy(c => c.Embedding.L2Distance(inputVector))
            .Take(topK)
            .AsNoTracking()
            .ToListAsync();
    }
}