using FluentValidation;

namespace RagChat.Application.Features.Chats.Commands.RenameSession;

public class RenameChatSessionCommandValidator : AbstractValidator<RenameChatSessionCommand>
{
    public RenameChatSessionCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Session ID is required.");

        RuleFor(x => x.NewTitle)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");
    }
}
