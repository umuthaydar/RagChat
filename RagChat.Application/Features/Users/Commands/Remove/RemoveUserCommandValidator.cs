using FluentValidation;

namespace RagChat.Application.Features.Users.Commands.Remove;

public class RemoveUserCommandValidator : AbstractValidator<RemoveUserCommand>
{
    public RemoveUserCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty();
    }
}
