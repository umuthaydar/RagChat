using MediatR;
using RagChat.Application.Common;
using RagChat.Application.Models;

namespace RagChat.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string AccessToken, string RefreshToken, string IpAddress) 
    : IRequest<Result<AuthResponse>>;