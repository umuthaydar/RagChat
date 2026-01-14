namespace RagChat.Application.Interfaces;

public interface ILlmService
{
    IAsyncEnumerable<string> StreamResponseAsync(string prompt, CancellationToken cancellationToken = default);
}
