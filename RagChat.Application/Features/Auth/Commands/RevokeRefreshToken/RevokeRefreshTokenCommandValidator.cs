using FluentValidation;

namespace RagChat.Application.Features.Auth.Commands.RevokeRefreshToken;

public class RevokeRefreshTokenCommandValidator : AbstractValidator<RevokeRefreshTokenCommand>
{
    public RevokeRefreshTokenCommandValidator()
    {
        RuleFor(v => v.Token).NotEmpty();
    }
}

