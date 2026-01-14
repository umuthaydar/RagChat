using FluentValidation;

namespace RagChat.Application.Features.Workspaces.Queries.GetList;

public class GetUserWorkspacesQueryValidator : AbstractValidator<GetUserWorkspacesQuery>
{
    public GetUserWorkspacesQueryValidator()
    {
    }
}