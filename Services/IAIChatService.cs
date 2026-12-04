namespace DevMind.API.Services;

public interface IAIChatService
{
    Task<string> GenerateResponseAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}