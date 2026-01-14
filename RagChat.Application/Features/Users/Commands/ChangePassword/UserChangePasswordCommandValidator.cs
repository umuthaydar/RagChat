using FluentValidation;

namespace RagChat.Application.Features.Users.Commands.ChangePassword;

public class UserChangePasswordCommandValidator : AbstractValidator<UserChangePasswordCommand>
{
    public UserChangePasswordCommandValidator()
    {
        RuleFor(v => v.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(v => v.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(8).WithMessage("New password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain a digit.")
            .NotEqual(v => v.CurrentPassword).WithMessage("New password must be different from current password.");
    }
}