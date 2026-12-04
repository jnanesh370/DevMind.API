
using System.Collections.Concurrent;
using DevMind.API.Models;

namespace DevMind.API.Services;

public sealed class ConversationMemoryService
{
    private readonly ConcurrentDictionary<
        string, List<ChatMessage>> conversations = new();

    public void AddMessage(string conversationId, ChatMessage message)
    {
        var history = conversations.GetOrAdd(
            conversationId, _ => new List<ChatMessage>());

        lock (history)
        {
            history.Add(message);
        }
    }

    public List<ChatMessage> GetHistory(string conversationId)
    {
        if (!conversations.TryGetValue(conversationId, out var history))
            return [];

        lock (history)
        {
            return history.ToList();
        }
    }

    public void ClearHistory(string conversationId)
    {
        conversations.TryRemove(conversationId, out _);
    }
}
