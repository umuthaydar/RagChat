using Microsoft.AspNetCore.Http;

namespace RagChat.Application.Interfaces.Storage;

public interface IFileStorageService
{
    Task<string> UploadAsync(IFormFile file, Guid workspaceId, CancellationToken cancellationToken);   
    Task DeleteAsync(string filePath, CancellationToken cancellationToken);
}
