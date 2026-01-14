using FluentValidation;

namespace RagChat.Application.Features.Workspaces.Commands.Delete;

public class DeleteWorkspaceCommandValidator : AbstractValidator<DeleteWorkspaceCommand>
{
    public DeleteWorkspaceCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Workspace ID is required.");
    }
}
