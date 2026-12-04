namespace DevMind.API.Models;

public sealed class OllamaTokenUsage
{
    public int PromptEvalCount { get; set; }

    public int EvalCount { get; set; }

    public long TotalDuration { get; set; }

    public long LoadDuration { get; set; }

    public long PromptEvalDuration { get; set; }

    public long EvalDuration { get; set; }

    public int TotalTokens =>
        PromptEvalCount + EvalCount;
}