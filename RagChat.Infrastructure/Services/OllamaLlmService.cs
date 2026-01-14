using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RagChat.Application.Interfaces;
using RagChat.Infrastructure.Settings;

namespace RagChat.Infrastructure.Services;

public class OllamaLlmService : ILlmService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaLlmService> _logger;
    private readonly OllamaSettings _settings;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OllamaLlmService(
        HttpClient httpClient, 
        ILogger<OllamaLlmService> logger,
        IOptions<OllamaSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
    }

    public async IAsyncEnumerable<string> StreamResponseAsync(
        string prompt, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        const string requestUrl = "/api/generate";

        var requestObj = new
        {
            model = _settings.ChatModel,
            prompt = prompt,
            stream = true,
            options = new 
            {
                temperature = 0.1,
                num_ctx = 4096,
                top_k = 40,
                top_p = 0.9
            }
        };

        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl);
        requestMessage.Content = new StringContent(
            JsonSerializer.Serialize(requestObj), 
            Encoding.UTF8, 
            "application/json");

        using var response = await _httpClient.SendAsync(
            requestMessage, 
            HttpCompletionOption.ResponseHeadersRead, 
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Ollama Error ({StatusCode}): {Error}. Model: {Model}", 
                response.StatusCode, errorContent, _settings.ChatModel);
            
            throw new HttpRequestException($"Ollama API Error: {response.StatusCode} - {errorContent}");
        }

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (true)
        {
            if (cancellationToken.IsCancellationRequested) break;

            var line = await reader.ReadLineAsync();
            
            if (line == null) break; 
            
            if (string.IsNullOrWhiteSpace(line)) continue;

            OllamaResponse? chunk = null;
            try 
            {
                chunk = JsonSerializer.Deserialize<OllamaResponse>(line, _jsonOptions);
            }
            catch(JsonException)
            {
                _logger.LogWarning("Received malformed JSON from Ollama: {Line}", line);
                continue; 
            }
            
            if (chunk != null)
            {
                if (!string.IsNullOrEmpty(chunk.Response))
                {
                    yield return chunk.Response;
                }
                
                if (chunk.Done) break;
            }
        }
    }

    private class OllamaResponse
    {
        [JsonPropertyName("response")]
        public string Response { get; set; } = string.Empty;

        [JsonPropertyName("done")]
        public bool Done { get; set; }
    }
}