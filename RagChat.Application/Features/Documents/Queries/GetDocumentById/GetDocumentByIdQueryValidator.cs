using FluentValidation;

namespace RagChat.Application.Features.Documents.Queries.GetDocumentById;

public class GetDocumentByIdQueryValidator : AbstractValidator<GetDocumentByIdQuery>
{
    public GetDocumentByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
