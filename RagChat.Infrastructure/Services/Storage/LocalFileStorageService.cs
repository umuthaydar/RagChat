using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using RagChat.Application.Interfaces.Storage;

namespace RagChat.Infrastructure.Services.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;
    private const string UploadFolderName = "Uploads";

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> UploadAsync(IFormFile file, Guid workspaceId, CancellationToken cancellationToken)
    {
        var uploadPath = Path.Combine(_environment.ContentRootPath, "Resources", UploadFolderName, workspaceId.ToString());

        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        var fileExtension = Path.GetExtension(file.FileName);
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        
        var fullPath = Path.Combine(uploadPath, uniqueFileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return fullPath;
    }

    public Task DeleteAsync(string filePath, CancellationToken cancellationToken)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        
        return Task.CompletedTask;
    }
}
