using MediatR;
using Microsoft.EntityFrameworkCore;
using RagChat.Application.Common;
using RagChat.Application.Interfaces.Repositories;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Auth.Commands.RevokeRefreshToken;

public class RevokeRefreshTokenCommandHandler : IRequestHandler<RevokeRefreshTokenCommand, Result>
{
    private readonly IReadRepository<RefreshTokenEntity, Guid> _readRepository;
    private readonly IWriteRepository<RefreshTokenEntity, Guid> _writeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RevokeRefreshTokenCommandHandler(
        IReadRepository<RefreshTokenEntity, Guid> readRepository,
        IWriteRepository<RefreshTokenEntity, Guid> writeRepository,
        IUnitOfWork unitOfWork)
    {
        _readRepository = readRepository;
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenEntity = await _readRepository.Query()
            .FirstOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

        if (tokenEntity == null)
        {
            return Result.Failure(Error.NotFound("RefreshToken", "Token not found"));
        }

        if (tokenEntity.Revoked != null)
        {
            return Result.Failure(Error.General("Auth.TokenRevoked", "Token is already revoked."));
        }

        tokenEntity.Revoked = DateTime.UtcNow;
        tokenEntity.RevokedByIp = request.IpAddress ?? "Unknown";
        
        tokenEntity.ReasonRevoked = "Manual Revoke (Logout)"; 
        
        _writeRepository.Update(tokenEntity);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}