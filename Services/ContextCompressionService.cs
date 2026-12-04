namespace DevMind.API.Services;

public sealed class ContextCompressionService(
    OllamaChatService chatService)
{
    public Task<string> CompressAsync(
        string question,
        string context,
        CancellationToken cancellationToken = default)
    {
        return chatService.CompressContextAsync(
            question,
            context,
            cancellationToken);
    }
}