using OpenAI.Chat;

namespace DevMind.API.Services;

public sealed class AzureOpenAIService(ChatClient chatClient)
    : IAIChatService
{
    public async Task<string> AskAsync(string question)
    {
        var response = await chatClient.CompleteChatAsync(question);

        return response.Value.Content[0].Text;
    }
    public async Task<string> GenerateResponseAsync(
    string prompt,
    CancellationToken cancellationToken = default)
    {
        var messages = new ChatMessage[]
        {
        new UserChatMessage(prompt)
        };

        var response = await chatClient.CompleteChatAsync(
            messages,
            cancellationToken: cancellationToken);

        return response.Value.Content[0].Text;
    }
}