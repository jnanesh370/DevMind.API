using System.Text.Json;
using DevMind.API.Models;

namespace DevMind.API.Services;

public sealed class RedisConversationMemoryService(
    RedisCacheService redisCache)
{
    public async Task AddMessageAsync(
        string conversationId,
        ChatMessage message)
    {
        var key = $"conversation:{conversationId}";

        var historyJson = await redisCache.GetAsync(key);

        var history = string.IsNullOrEmpty(historyJson)
            ? new List<ChatMessage>()
            : JsonSerializer.Deserialize<List<ChatMessage>>(historyJson)
                ?? [];

        history.Add(message);

        await redisCache.SetAsync(
            key,
            JsonSerializer.Serialize(history),
            TimeSpan.FromHours(24));
    }

    public async Task<List<ChatMessage>> GetHistoryAsync(
        string conversationId)
    {
        var key = $"conversation:{conversationId}";

        var historyJson = await redisCache.GetAsync(key);

        if (string.IsNullOrEmpty(historyJson))
            return [];

        return JsonSerializer.Deserialize<List<ChatMessage>>(historyJson)
            ?? [];
    }

    public async Task ClearHistoryAsync(string conversationId)
    {
        await redisCache.DeleteAsync($"conversation:{conversationId}");
    }
}