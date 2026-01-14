using FluentValidation;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.Remove;

public class RemoveWorkspaceMemberCommandValidator : AbstractValidator<RemoveWorkspaceMemberCommand>
{
    public RemoveWorkspaceMemberCommandValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
    }
}
