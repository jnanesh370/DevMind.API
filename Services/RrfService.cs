
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DevMind.API.Services;

public class RrfService
{
    public string Combine(
        string semanticJson,
        string keywordJson,
        int limit,
        int k = 60)
    {
        var results = new Dictionary<string, RrfEntry>();

        AddResults(semanticJson, isSemantic: true);
        AddResults(keywordJson, isSemantic: false);

        var combinedResults = results.Values
            .OrderByDescending(x => x.Score)
            .Take(limit)
            .ToList();

        foreach (var entry in combinedResults)
        {
            entry.Point["rrfScore"] = entry.Score;
            entry.Point["semanticRank"] = entry.SemanticRank;
            entry.Point["keywordRank"] = entry.KeywordRank;
        }

        return JsonSerializer.Serialize(new
        {
            points = combinedResults.Select(x => x.Point)
        });

        void AddResults(string json, bool isSemantic)
        {
            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(
                    "result", out var resultElement) ||
                !resultElement.TryGetProperty(
                    "points", out var pointsElement))
            {
                return;
            }

            int rank = 0;

            foreach (var pointElement in pointsElement.EnumerateArray())
            {
                rank++;

                if (!pointElement.TryGetProperty(
                        "id", out var idElement))
                    continue;

                string id = idElement.ToString();

                if (!results.TryGetValue(id, out var entry))
                {
                    var point = JsonNode.Parse(
                        pointElement.GetRawText())!.AsObject();

                    entry = new RrfEntry
                    {
                        Point = point
                    };

                    results[id] = entry;
                }

                entry.Score += 1.0 / (k + rank);

                if (isSemantic)
                    entry.SemanticRank = rank;
                else
                    entry.KeywordRank = rank;
            }
        }
    }

    private class RrfEntry
    {
        public JsonObject Point { get; set; } = new();

        public double Score { get; set; }

        public int? SemanticRank { get; set; }

        public int? KeywordRank { get; set; }
    }
}
