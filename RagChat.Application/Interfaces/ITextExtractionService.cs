namespace RagChat.Application.Interfaces;

public interface ITextExtractionService
{
    Task<string> ExtractTextAsync(string filePath);
}
