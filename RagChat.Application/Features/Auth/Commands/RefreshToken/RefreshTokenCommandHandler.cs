using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RagChat.Application.Common;
using RagChat.Application.Common.Settings;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Identity;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken;

namespace RagChat.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly ITokenService _tokenService;
    private readonly IReadRepository<RefreshTokenEntity, Guid> _refreshTokenReadRepository;
    private readonly IWriteRepository<RefreshTokenEntity, Guid> _refreshTokenWriteRepository;
    private readonly UserManager<User> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenCommandHandler(
        ITokenService tokenService,
        IReadRepository<RefreshTokenEntity, Guid> refreshTokenReadRepository,
        IWriteRepository<RefreshTokenEntity, Guid> refreshTokenWriteRepository,
        UserManager<User> userManager,
        IUnitOfWork unitOfWork,
        IOptions<JwtSettings> jwtOptions)
    {
        _tokenService = tokenService;
        _refreshTokenReadRepository = refreshTokenReadRepository;
        _refreshTokenWriteRepository = refreshTokenWriteRepository;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        if (principal == null)
            return Result<AuthResponse>.Failure(Error.General("Auth.InvalidToken", "Invalid access token."));

        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Result<AuthResponse>.Failure(Error.General("Auth.InvalidToken", "Invalid token claims."));

        var storedToken = await _refreshTokenReadRepository.Query()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken);

        if (storedToken == null)
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.InvalidToken", "Refresh token not found."));
        }

        if (storedToken.Revoked != null)
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.TokenReused", "This token has already been used. Security alert!"));
        }

        if (!storedToken.IsActive || storedToken.UserId.ToString() != userId)
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.InvalidToken", "Invalid or expired refresh token."));
        }

        var user = storedToken.User;

        if (!user.IsActive )
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.UserInactive", "User account is inactive."));
        }

        storedToken.Revoked = DateTime.UtcNow;
        storedToken.RevokedByIp = request.IpAddress;
        
        _refreshTokenWriteRepository.Update(storedToken);

        var roles = await _userManager.GetRolesAsync(user);
        
        var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
        var newRefreshTokenString = _tokenService.GenerateRefreshToken();

        var newRefreshTokenEntity = new RefreshTokenEntity
        {
            Token = newRefreshTokenString,
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays), 
            Created = DateTime.UtcNow,
            CreatedByIp = request.IpAddress 
        };

        storedToken.ReplacedByToken = newRefreshTokenString;

        await _refreshTokenWriteRepository.AddAsync(newRefreshTokenEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthResponse>.Success(new AuthResponse(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshTokenString,
            Expiration: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            UserId: user.Id,
            Email: user.Email!,
            FullName: $"{user.FirstName} {user.LastName}"
        ));
    }
}
