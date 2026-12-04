namespace DevMind.API.Models;

public sealed class DocumentUploadRequest
{
    public string FileName { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}