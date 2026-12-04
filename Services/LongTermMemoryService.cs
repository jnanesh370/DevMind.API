
using DevMind.API.Models;

namespace DevMind.API.Services;

public sealed class LongTermMemoryService(
    OllamaEmbeddingService embeddingService,
    QdrantService qdrantService,
    OllamaChatService chatService)
{

    public async Task<List<string>> ExtractAndSaveMemoriesAsync(
        string userId,
        string message,
        CancellationToken cancellationToken = default)
    {
        var memories = await chatService.ExtractMemoriesAsync(
            message, cancellationToken);

        foreach (var content in memories)
        {
            if (string.IsNullOrWhiteSpace(content))
                continue;

            await SaveMemoryAsync(
                new UserMemory
                {
                    UserId = userId,
                    Content = content,
                    CreatedAt = DateTime.UtcNow
                },
                cancellationToken);
        }

        return memories;
    }

    public async Task SaveMemoryAsync(
        UserMemory memory,
        CancellationToken cancellationToken = default)
    {
        var vector = await embeddingService.GenerateEmbeddingAsync(
            memory.Content,
            cancellationToken);

        await qdrantService.UpsertUserMemoryAsync(
            Guid.NewGuid(),
            vector,
            memory.UserId,
            memory.Content,
            memory.CreatedAt,
            cancellationToken);
    }

    public async Task<string> SearchMemoriesAsync(
        string userId,
        string query,
        CancellationToken cancellationToken = default)
    {
        var vector = await embeddingService.GenerateEmbeddingAsync(
            query,
            cancellationToken);

        return await qdrantService.SearchUserMemoriesAsync(
            vector,
            userId,
            5,
            cancellationToken);
    }
}
