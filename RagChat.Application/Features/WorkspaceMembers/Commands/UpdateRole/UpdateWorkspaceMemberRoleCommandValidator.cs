using FluentValidation;

namespace RagChat.Application.Features.WorkspaceMembers.Commands.UpdateRole;

public class UpdateWorkspaceMemberRoleCommandValidator : AbstractValidator<UpdateWorkspaceMemberRoleCommand>
{
    public UpdateWorkspaceMemberRoleCommandValidator()
    {
        RuleFor(x => x.WorkspaceId)
            .NotEmpty();

        RuleFor(x => x.MemberId)
            .NotEmpty();

        RuleFor(x => x.NewRole)
            .IsInEnum();
    }
}
