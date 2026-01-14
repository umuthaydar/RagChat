using FluentValidation;

namespace RagChat.Application.Features.Workspaces.Queries.GetById;

public class GetWorkspaceByIdQueryValidator : AbstractValidator<GetWorkspaceByIdQuery>
{
    public GetWorkspaceByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}