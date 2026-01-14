using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using RagChat.Application.Common;
using RagChat.Application.Common.Settings;
using RagChat.Application.Interfaces;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Identity;
using RefreshTokenEntity = RagChat.Domain.Entities.Identity.RefreshToken; 

namespace RagChat.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IWriteRepository<RefreshTokenEntity, Guid> _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;

    public LoginCommandHandler(
        UserManager<User> userManager,
        ITokenService tokenService,
        IWriteRepository<RefreshTokenEntity, Guid> refreshTokenRepository,
        IUnitOfWork unitOfWork,
        IOptions<JwtSettings> jwtOptions)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.Fail", "Invalid email or password."));
        }

        if (!user.IsActive)
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.UserInactive", "User account is inactive."));
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Result<AuthResponse>.Failure(Error.General("Auth.Locked", "Account is locked. Try again later."));
        }

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return Result<AuthResponse>.Failure(Error.General("Auth.Fail", "Invalid email or password."));
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshTokenString = _tokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshTokenEntity
        {
            Token = refreshTokenString,
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays), 
            Created = DateTime.UtcNow,
            CreatedByIp = request.IpAddress,
        };

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: refreshTokenString,
            Expiration: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes), 
            UserId: user.Id,
            Email: user.Email!,
            FullName: $"{user.FirstName} {user.LastName}"
        );

        return Result<AuthResponse>.Success(response);
    }
}
