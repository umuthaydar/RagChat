using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string Token, string NewPassword) : IRequest<Result>;
