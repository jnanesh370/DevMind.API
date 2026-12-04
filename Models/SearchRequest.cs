
namespace DevMind.API.Models;

public sealed class SearchRequest
{
    public string Query { get; set; } = string.Empty;

    public int Limit { get; set; } = 5;
    public string FileName { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
}
