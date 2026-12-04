namespace DevMind.API.Models;

public sealed class ConversationRequest
{
    public string ConversationId { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}