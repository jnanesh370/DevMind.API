
namespace DevMind.API.Configuration;

public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string Url { get; set; } = string.Empty;

    public string EmbeddingModel { get; set; } = string.Empty;
}
