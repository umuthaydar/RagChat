using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Auth.Commands.RevokeRefreshToken;

public record RevokeRefreshTokenCommand(string Token, string? IpAddress) : IRequest<Result>;
