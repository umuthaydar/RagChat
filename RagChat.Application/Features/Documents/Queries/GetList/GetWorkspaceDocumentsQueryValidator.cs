using FluentValidation;

namespace RagChat.Application.Features.Documents.Queries.GetList;

public class GetWorkspaceDocumentsQueryValidator : AbstractValidator<GetWorkspaceDocumentsQuery>
{
    public GetWorkspaceDocumentsQueryValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty().WithMessage("Workspace ID is required.");
    }
}
