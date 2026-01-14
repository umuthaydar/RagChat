using FluentValidation;

namespace RagChat.Application.Features.WorkspaceMembers.Queries.GetList;

public class GetWorkspaceMembersQueryValidator : AbstractValidator<GetWorkspaceMembersQuery>
{
    public GetWorkspaceMembersQueryValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty();
    }
}