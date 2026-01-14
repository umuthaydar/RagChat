using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RagChat.Application.Interfaces;
using RagChat.Infrastructure.Settings;

namespace RagChat.Infrastructure.Services;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaEmbeddingService> _logger;
    private readonly OllamaSettings _settings;

    public OllamaEmbeddingService(
        HttpClient httpClient, 
        ILogger<OllamaEmbeddingService> logger,
        IOptions<OllamaSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var requestObj = new
        {
            model = _settings.EmbeddingModel,
            prompt = text,
            options = new
            {
                temperature = 0 
            }
        };

        using var content = new StringContent(
            JsonSerializer.Serialize(requestObj), 
            Encoding.UTF8, 
            "application/json");

        try
        {
            var response = await _httpClient.PostAsync("/api/embeddings", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Ollama API Error: {response.StatusCode}, Detail: {errorContent}");
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OllamaResponse>(jsonString);

            if (result?.Embedding == null || result.Embedding.Length == 0)
            {
                _logger.LogWarning("Ollama returned empty embedding. Is the model loaded? Model: {Model}", _settings.EmbeddingModel);
                return Array.Empty<float>();
            }

            return result.Embedding;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not reach Ollama service. Is Ollama running?");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while generating embedding.");
            throw; 
        }
    }

    private class OllamaResponse
    {
        [JsonPropertyName("embedding")]
        public float[] Embedding { get; set; } = Array.Empty<float>();
    }
}