using FluentValidation;

namespace RagChat.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(v => v.AccessToken).NotEmpty().WithMessage("Access Token is required.");
        RuleFor(v => v.RefreshToken).NotEmpty().WithMessage("Refresh Token is required.");
    }
}