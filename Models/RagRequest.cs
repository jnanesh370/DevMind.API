namespace DevMind.API.Models;

public sealed class RagRequest
{
    public string Question { get; set; } = string.Empty;

    public int Limit { get; set; } = 3;

    public string AnswerMode { get; set; } = "concise";
}