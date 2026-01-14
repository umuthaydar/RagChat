using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Workspaces.Commands.Delete;

public record DeleteWorkspaceCommand(Guid Id) : IRequest<Result>;
