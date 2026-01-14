using RagChat.Application.Interfaces.Repositories;
using RagChat.Infrastructure.Persistence;

namespace RagChat.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly RagChatDbContext _context;

    public UnitOfWork(RagChatDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {        
        return await _context.SaveChangesAsync(cancellationToken);
    }
}