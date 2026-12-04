namespace DevMind.API.Services;

public sealed class RagEvaluationService
{
    public object Evaluate(
        string actualAnswer,
        string[] expectedKeywords)
    {
        var matchedKeywords = expectedKeywords
            .Where(keyword =>
                actualAnswer.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var score = expectedKeywords.Length == 0
            ? 0
            : (double)matchedKeywords.Length /
              expectedKeywords.Length;

        return new
        {
            Score = Math.Round(score, 2),
            MatchedKeywords = matchedKeywords,
            MissingKeywords = expectedKeywords
                .Except(
                    matchedKeywords,
                    StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            TotalKeywords = expectedKeywords.Length
        };
    }
}