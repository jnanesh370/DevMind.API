
namespace DevMind.API.Services;

public sealed class AgentService(
    OllamaChatService chatService)
{
    public async Task<string> DecideActionAsync(
        string question,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
            return "Invalid";

        var decision = await chatService.DecideAgentActionAsync(
            question, cancellationToken);

        if (decision.Contains(
            "Calculator",
            StringComparison.OrdinalIgnoreCase))
            return "Calculator";

        if (decision.Contains(
            "RAG",
            StringComparison.OrdinalIgnoreCase))
            return "RAG";

        return "RAG";
    }
}
