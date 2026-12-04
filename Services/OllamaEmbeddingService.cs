
using System.Net.Http.Json;
using DevMind.API.Configuration;
using Microsoft.Extensions.Options;

namespace DevMind.API.Services;

public sealed class OllamaEmbeddingService(
    HttpClient httpClient,
    IOptions<OllamaOptions> options)
{
    private readonly string _embeddingModel = options.Value.EmbeddingModel;

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = _embeddingModel,
            input = text
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/embed",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaEmbeddingResponse>(
                cancellationToken: cancellationToken);

        return result?.Embeddings[0]
            ?? throw new InvalidOperationException(
                "Ollama returned an empty embedding.");
    }

    private sealed class OllamaEmbeddingResponse
    {
        public float[][] Embeddings { get; set; } = [];
    }
}
