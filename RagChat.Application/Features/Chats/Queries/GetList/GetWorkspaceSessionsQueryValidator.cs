using FluentValidation;

namespace RagChat.Application.Features.Chats.Queries.GetList;

public class GetWorkspaceSessionsQueryValidator : AbstractValidator<GetWorkspaceSessionsQuery>
{
    public GetWorkspaceSessionsQueryValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty();
    }
}
