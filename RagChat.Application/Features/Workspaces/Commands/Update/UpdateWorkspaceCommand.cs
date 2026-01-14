using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Features.Workspaces.Commands.Update;

public record UpdateWorkspaceCommand(Guid Id, string Name, string Description) : IRequest<Result<Guid>>;