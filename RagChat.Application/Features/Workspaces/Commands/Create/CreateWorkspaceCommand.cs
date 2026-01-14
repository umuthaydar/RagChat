using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Workspaces.Commands.Create;

public record CreateWorkspaceCommand(string Name, string Description) : IRequest<Result<Guid>>;