
namespace DevMind.API.Models;

public sealed class ChatRequest
{
    public string Question { get; set; } = string.Empty;
}
public record EvaluationRequest(
    string ActualAnswer,
    string[]? ExpectedKeywords);
public record LlmEvaluationRequest(
    string Question,
    string ExpectedAnswer,
    string ActualAnswer);