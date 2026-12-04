using System.Text.Json;
using DevMind.API.Models;

namespace DevMind.API.Services;

public sealed class SemanticCacheService(
    OllamaEmbeddingService embeddingService,
    QdrantService qdrantService)
{
    public async Task SaveAsync(
        SemanticCacheEntry entry,
        CancellationToken cancellationToken = default)
    {
        var vector = await embeddingService.GenerateEmbeddingAsync(
            entry.Question,
            cancellationToken);

        await qdrantService.UpsertCacheAsync(
            entry.Id,
            vector,
            entry.Question,
            entry.Answer,
            entry.CreatedAt,
            cancellationToken);
    }

    public async Task<string?> GetCachedAnswerAsync(
        string question,
        float threshold = 0.90f,
        CancellationToken cancellationToken = default)
    {
        var vector = await embeddingService.GenerateEmbeddingAsync(
            question,
            cancellationToken);

        var resultJson = await qdrantService.SearchCacheAsync(
            vector,
            1,
            cancellationToken);

        using var document = JsonDocument.Parse(resultJson);

        var points = document.RootElement
            .GetProperty("result")
            .GetProperty("points");

        if (points.GetArrayLength() == 0)
            return null;

        var point = points[0];

        var score = point.GetProperty("score").GetSingle();

        if (score < threshold)
            return null;

        return point.GetProperty("payload")
            .GetProperty("answer")
            .GetString();
    }
}