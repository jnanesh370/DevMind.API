
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DevMind.API.Services;

public sealed class RerankingService(OllamaChatService chatService)
{
    public async Task<string> RerankAsync(
        string question,
        string hybridJson,
        CancellationToken cancellationToken = default)
    {
        var root = JsonNode.Parse(hybridJson)
            ?? throw new InvalidOperationException(
                "Invalid hybrid search response.");

        var points = root["points"]?.AsArray()
            ?? throw new InvalidOperationException(
                "Hybrid search response contains no points.");

        if (points.Count == 0)
            return hybridJson;

        // 1. Prepare candidate documents for the LLM.
        var candidates = points
            .Where(p => p?["id"] != null &&
                        p["payload"]?["text"] != null)
            .Select(p => new
            {
                id = p!["id"]!.ToString(),
                text = p["payload"]!["text"]!.ToString()
            })
            .ToList();

        if (candidates.Count == 0)
            return hybridJson;

        var candidatesJson = JsonSerializer.Serialize(candidates);

        // 2. Ask Ollama to rank the candidate IDs.
        var rankedIds = await chatService.RerankAsync(
            question,
            candidatesJson,
            cancellationToken);
        Console.WriteLine("=== OLLAMA RERANKING OUTPUT ===");

        foreach (var id in rankedIds)
        {
            Console.WriteLine(id);
        }

        Console.WriteLine("===============================");
        // 3. Build a ranking dictionary.
        var ranking = new Dictionary<string, int>();

        for (int i = 0; i < rankedIds.Count; i++)
        {
            var id = rankedIds[i];

            if (candidates.Any(c => c.id == id) &&
                !ranking.ContainsKey(id))
            {
                ranking[id] = i + 1;
            }
        }

        // 4. Reorder original Qdrant points.
        var orderedPoints = points
            .Where(p => p != null)
            .OrderBy(p =>
            {
                var id = p!["id"]?.ToString() ?? "";
                return ranking.TryGetValue(id, out var rank)
                    ? rank
                    : int.MaxValue;
            })
            .ToList();

        // 5. Preserve original point data and add rerankRank.
        var resultPoints = new JsonArray();

        for (int i = 0; i < orderedPoints.Count; i++)
        {
            var point = orderedPoints[i]!.DeepClone().AsObject();
            point["rerankRank"] = i + 1;
            resultPoints.Add(point);
        }

        var result = new JsonObject
        {
            ["points"] = resultPoints
        };

        return result.ToJsonString();
    }
}
