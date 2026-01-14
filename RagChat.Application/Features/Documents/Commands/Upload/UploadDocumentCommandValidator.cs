using FluentValidation;

namespace RagChat.Application.Features.Documents.Commands.Upload;

public class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    private readonly string[] _allowedExtensions = { ".pdf", ".txt", ".md" };

    public UploadDocumentCommandValidator()
    {
        RuleFor(x => x.WorkspaceId)
            .NotEmpty().WithMessage("Workspace ID is required.");

        RuleFor(x => x.File)
            .NotNull().WithMessage("File is required.")
            .Must(file => file.Length > 0).WithMessage("File cannot be empty.")
            .Must(file => file.Length <= 10 * 1024 * 1024).WithMessage("File size must be less than 10MB.")
            .Must(HaveAllowedExtension).WithMessage($"Only {string.Join(", ", _allowedExtensions)} files are allowed.");
    }

    private bool HaveAllowedExtension(Microsoft.AspNetCore.Http.IFormFile file)
    {
        if (file is null) return false;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return _allowedExtensions.Contains(ext);
    }
}