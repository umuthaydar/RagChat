using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Users.Commands.ChangePassword;

public record UserChangePasswordCommand(string CurrentPassword, string NewPassword) : IRequest<Result>;