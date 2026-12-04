using DevMind.API.Services;

namespace DevMind.API.Services;

public sealed class SemanticChunkingService(
    OllamaEmbeddingService embeddingService)
{
    public async Task<List<string>> SplitAsync(
        string text,
        double similarityThreshold = 0.65,
        CancellationToken cancellationToken = default)
    {
        var sentences = System.Text.RegularExpressions.Regex
    .Split(text, @"(?<=[!?])\s+|(?<=\.)\s+(?=[A-Z])")
    .Where(s => !string.IsNullOrWhiteSpace(s))
    .Select(s => s.Trim())
    .ToArray();

        var chunks = new List<string>();

        if (sentences.Length == 0)
            return chunks;

        var embeddings = new List<float[]>();

        foreach (var sentence in sentences)
        {
            var embedding = await embeddingService
                .GenerateEmbeddingAsync(
                    sentence,
                    cancellationToken);

            embeddings.Add(embedding);
        }

        var currentChunk = sentences[0];

        for (int i = 1; i < sentences.Length; i++)
        {
            var similarity = CalculateCosineSimilarity(
                embeddings[i - 1],
                embeddings[i]);

            if (similarity < similarityThreshold)
            {
                chunks.Add(currentChunk);
                currentChunk = sentences[i];
            }
            else
            {
                currentChunk += " " + sentences[i];
            }
        }

        chunks.Add(currentChunk);

        return chunks;
    }

    private static double CalculateCosineSimilarity(
        float[] a,
        float[] b)
    {
        double dotProduct = 0;
        double magnitudeA = 0;
        double magnitudeB = 0;

        for (int i = 0; i < a.Length; i++)
        {
            dotProduct += a[i] * b[i];
            magnitudeA += a[i] * a[i];
            magnitudeB += b[i] * b[i];
        }

        if (magnitudeA == 0 || magnitudeB == 0)
            return 0;

        return dotProduct /
            (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
    }
}