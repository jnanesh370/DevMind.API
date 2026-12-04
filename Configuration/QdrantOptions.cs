
namespace DevMind.API.Configuration;

public sealed class QdrantOptions
{
    public const string SectionName = "Qdrant";

    public string Url { get; set; } = string.Empty;
}
