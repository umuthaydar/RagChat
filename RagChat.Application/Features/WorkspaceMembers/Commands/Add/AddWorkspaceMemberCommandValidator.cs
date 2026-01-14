using FluentValidation;
using RagChat.Domain.Enums;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Add;

public class AddWorkspaceMemberCommandValidator : AbstractValidator<AddWorkspaceMemberCommand>
{
    public AddWorkspaceMemberCommandValidator()
    {
        RuleFor(x => x.WorkspaceId)
            .NotEmpty().WithMessage("Workspace ID is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid role specified.")
            .Must(r => r != WorkspaceRole.Owner)
            .WithMessage("Cannot add a member as Owner directly. Ownership must be transferred.");
    }
}