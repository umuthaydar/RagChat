using FluentValidation;

namespace RagChat.Application.Features.Chats.Queries.GetMessages;

public class GetSessionMessagesQueryValidator : AbstractValidator<GetSessionMessagesQuery>
{
    public GetSessionMessagesQueryValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
    }
}
