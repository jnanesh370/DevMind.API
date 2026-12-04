
using DevMind.API.Models;
using System.Net.Http.Json;
using System.Text.Json;
namespace DevMind.API.Services;
using System.Text.Json.Serialization;

public sealed class OllamaChatService(HttpClient httpClient)
    : IAIChatService
{
    public async Task<string> GenerateResponseAsync(
    string prompt,
    CancellationToken cancellationToken = default)
    {
        return await GenerateAnswerAsync(
            prompt,
            context: string.Empty,
            cancellationToken: cancellationToken);
    }
    public async Task<string> GenerateAnswerAsync(
     string question,
     string context,
     string answerMode = "concise",
     CancellationToken cancellationToken = default)
    {
        var answerInstruction = answerMode.ToLower() switch
        {
            "detailed" =>
                "Provide a detailed explanation with examples and technical details.",

            _ =>
                "Provide a short, clear and direct answer."
        };

        var prompt = $"""
    You are a document-based question answering system.

    Your task is to answer questions ONLY from the supplied context.

    IMPORTANT:
    - Every factual statement must be directly supported by the context.
    - Never use outside knowledge.
    - Never invent examples.
    - Never expand facts using assumptions.
    - If the context contains only one sentence, do not create
      additional technical details.

    If the answer is not explicitly available in the context,
    respond exactly:
    "I don't have enough information in my knowledge base."

    Context:
    {context}

    Question:
    {question}

    Answer:
    """;

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response
            ?? throw new InvalidOperationException(
                "Ollama returned an empty response.");
    }
    public async Task<List<string>> RerankAsync(
    string question,
    string candidatesJson,
    CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
    You are a document relevance ranking system.

    Rank the following document chunks based on how relevant
    they are to the user's question.

    Rules:
    - Rank the most relevant document first.
    - Consider meaning and context, not just matching keywords.
    - Use only the supplied documents.
    - Do not create or modify document IDs.
    - Include every supplied document ID exactly once.

    Question:
    {{question}}

    Documents:
    {{candidatesJson}}

    Return ONLY valid JSON in this format:
    {
        "rankedIds": ["document-id-1", "document-id-2"]
    }
    """;

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            format = "json",
            options = new
            {
                temperature = 0
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(result?.Response))
        {
            throw new InvalidOperationException(
                "Ollama returned an empty reranking response.");
        }

        var ranking = JsonSerializer.Deserialize<RerankResponse>(
            result.Response);

        return ranking?.RankedIds
            ?? throw new InvalidOperationException(
                "Ollama returned an invalid reranking response.");
    }

    public async Task<string> VerifyGroundingAsync(
        string question,
        string context,
        string answer,
        CancellationToken cancellationToken = default)
    {

        var prompt = $$"""
You are a strict factual grounding verification system.

Compare every factual claim in the answer against the supplied context.

Rules:
- Verify each factual claim separately.
- A claim is supported only when the context explicitly provides evidence.
- Do not use outside knowledge.
- Do not assume a technically correct statement is supported.
- For every supported claim, provide an exact supporting quote
  copied from the context.
- If no exact supporting quote exists, mark the claim unsupported.
- If even one factual claim is unsupported, isGrounded must be false.

Question:
{{question}}

Context:
{{context}}

Answer:
{{answer}}

Return ONLY valid JSON:
{
    "isGrounded": false,
    "reason": "Some claims are not supported by the context.",
    "unsupportedClaims": [
        "List unsupported factual claims here"
    ],
    "evidence": [
        "Exact quotes from the supplied context"
    ]
}
""";


        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            format = "json",
            options = new
            {
                temperature = 0
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response
            ?? throw new InvalidOperationException(
                "Ollama returned an empty verification response.");
    }
    public async Task<string> EvaluateAnswerAsync(
    string question,
    string expectedAnswer,
    string actualAnswer,
    CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
    You are an expert AI answer evaluator.

    Evaluate the actual answer against the expected answer.

    Question: {{question}}

    Expected Answer: {{expectedAnswer}}

    Actual Answer: {{actualAnswer}}

    Evaluate semantic correctness, not exact wording.

    Return ONLY valid JSON:
    {
        "score": 0,
        "reason": "Explanation",
        "isCorrect": false
    }

    Score must be between 0 and 5.
    """;

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            format = "json",
            options = new
            {
                temperature = 0
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response
            ?? throw new InvalidOperationException(
                "Ollama returned an empty evaluation.");
    }
    public async Task<string> RewriteQueryAsync(
    string question,
    CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
You are an expert search query optimizer for a .NET technical knowledge base.

Rewrite the user's question into a specific search query.

Rules:
1. Expand technical abbreviations when possible.
2. Preserve the original question's intent.
3. Include relevant technical concepts.
4. Do not invent technologies or requirements.
5. Return one plain-text search query.
6. Do not use quotation marks or explanations.

User question:
{{question}}
""";

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            options = new
            {
                temperature = 0
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response.Trim()
            ?? throw new InvalidOperationException(
                "Ollama returned an empty rewritten query.");
    }
    public async Task<string> CompressContextAsync(
    string question,
    string context,
    CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
You are an extractive context compression system.

Your task is to select only the exact sentences
that help answer the question.

STRICT RULES:
1. Copy sentences exactly as they appear in the context.
2. Do not paraphrase or rewrite sentences.
3. Do not add explanations or new facts.
4. Remove unrelated sentences.
5. If no relevant information exists, return:
   "No relevant context found."

Question:
{{question}}

Context:
{{context}}

Relevant sentences:
""";

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            options = new
            {
                temperature = 0
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response.Trim()
            ?? throw new InvalidOperationException(
                "Ollama returned empty compressed context.");
    }
    public async Task<string> DecideToolAsync(
    string question,
    CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
    You are an AI assistant.

    Decide whether the user needs the calculator tool.

    If the question requires multiplication, return:
    {"tool":"Multiply","a":25,"b":12}

    Otherwise return:
    {"tool":"None"}

    User question:
    {{question}}

    Return JSON only.
    """;

        var request = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = false,
            format = "json",
            options = new { temperature = 0 }
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response
            ?? throw new InvalidOperationException(
                "Ollama returned an empty response.");
    }
    public async Task<string> GetNativeToolCallAsync(
    string question,
    CancellationToken cancellationToken = default)
    {
        var tools = new[]
        {
        new
        {
            type = "function",
            function = new
            {
                name = "Add",
                description = "Add two numbers",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        a = new { type = "number" },
                        b = new { type = "number" }
                    },
                    required = new[] { "a", "b" }
                }
            }
        },
        new
        {
            type = "function",
            function = new
            {
                name = "Subtract",
                description = "Subtract the second number from the first",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        a = new { type = "number" },
                        b = new { type = "number" }
                    },
                    required = new[] { "a", "b" }
                }
            }
        },
        new
        {
            type = "function",
            function = new
            {
                name = "Multiply",
                description = "Multiply two numbers",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        a = new { type = "number" },
                        b = new { type = "number" }
                    },
                    required = new[] { "a", "b" }
                }
            }
        },
        new
        {
            type = "function",
            function = new
            {
                name = "Divide",
                description = "Divide the first number by the second number",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        a = new { type = "number" },
                        b = new { type = "number" }
                    },
                    required = new[] { "a", "b" }
                }
            }
        }
    };

        var request = new
        {
            model = "qwen2.5:1.5b",
            stream = false,
            messages = new[]
     {
        new
        {
            role = "user",
            content = question
        }
    },
            tools
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/chat", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> DecideAgentActionAsync(
        string question,
        CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
        You are an AI agent router.

        Choose exactly one action:
        - Calculator: arithmetic calculations.
        - RAG: questions about knowledge-base information.

        User question: {{question}}

        Return only one word: Calculator or RAG.
        """;

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            new
            {
                model = "qwen2.5:1.5b",
                prompt,
                stream = false
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        return result?.Response.Trim() ?? "RAG";
    }

    public async Task<string> GetMcpToolCallAsync(
        string question,
        List<McpCalculatorClient.McpToolInfo> availableTools,
        CancellationToken cancellationToken = default)
    {
        var tools = availableTools.Select(tool => new
        {
            type = "function",
            function = new
            {
                name = tool.Name,
                description = tool.Description,
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        a = new { type = "number" },
                        b = new { type = "number" }
                    },
                    required = new[] { "a", "b" }
                }
            }
        }).ToArray();

        var request = new
        {
            model = "qwen2.5:1.5b",
            stream = false,
            messages = new[]
            {
            new
            {
                role = "user",
                content = question
            }
        },
            tools
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/chat", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> GenerateChatResponseAsync(
        List<ChatMessage> messages,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = "qwen2.5:1.5b",
            stream = false,
            messages = messages.Select(m => new
            {
                role = m.Role,
                content = m.Content
            })
        };

        var response = await httpClient.PostAsJsonAsync(
            "/api/chat",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));

        return document.RootElement
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }


    public async Task<List<string>> ExtractMemoriesAsync(
        string conversationMessage,
        CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
        Extract useful long-term personal facts from the message.

        Rules:
        - Extract stable facts, skills, interests, and preferences.
        - Ignore temporary questions, greetings, and general information.
        - Do not invent facts.
        - Return valid JSON only.
        - Use this exact format:
          {"memories":["fact 1","fact 2"]}

        Message:
        {{conversationMessage}}
        """;

        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            new
            {
                model = "qwen2.5:1.5b",
                prompt,
                stream = false,
                format = "json"
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));

        var json = document.RootElement
            .GetProperty("response")
            .GetString();

        if (string.IsNullOrWhiteSpace(json))
            return [];

        var result = JsonSerializer.Deserialize<MemoryExtractionResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?.Memories ?? [];
    }
    public async Task<OllamaTokenUsage> GetTokenUsageAsync(
    string prompt,
    CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "/api/generate",
            new
            {
                model = "qwen2.5:1.5b",
                prompt,
                stream = false
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(
            cancellationToken: cancellationToken);

        if (result is null)
            throw new InvalidOperationException("Ollama returned an empty response.");

        return new OllamaTokenUsage
        {
            PromptEvalCount = result.PromptEvalCount,
            EvalCount = result.EvalCount,
            TotalDuration = result.TotalDuration,
            LoadDuration = result.LoadDuration,
            PromptEvalDuration = result.PromptEvalDuration,
            EvalDuration = result.EvalDuration
        };
    }
    public async IAsyncEnumerable<string> GenerateStreamAsync(
    string prompt,
    [System.Runtime.CompilerServices.EnumeratorCancellation]
    CancellationToken cancellationToken = default)
    {
        var requestBody = new
        {
            model = "qwen2.5:1.5b",
            prompt,
            stream = true
        };

        using var request = new HttpRequestMessage(
    HttpMethod.Post,
    "/api/generate")
        {
            Content = JsonContent.Create(requestBody)
        };

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(line))
                continue;

            using var document = JsonDocument.Parse(line);

            var root = document.RootElement;

            if (root.TryGetProperty("response", out var token))
            {
                var text = token.GetString();

                if (!string.IsNullOrEmpty(text))
                    yield return text;
            }

            if (root.TryGetProperty("done", out var done)
                && done.GetBoolean())
                yield break;
        }
    }
    private sealed class OllamaGenerateResponse
    {
        [JsonPropertyName("response")]
        public string Response { get; set; } = string.Empty;

        [JsonPropertyName("prompt_eval_count")]
        public int PromptEvalCount { get; set; }

        [JsonPropertyName("eval_count")]
        public int EvalCount { get; set; }

        [JsonPropertyName("total_duration")]
        public long TotalDuration { get; set; }

        [JsonPropertyName("load_duration")]
        public long LoadDuration { get; set; }

        [JsonPropertyName("prompt_eval_duration")]
        public long PromptEvalDuration { get; set; }

        [JsonPropertyName("eval_duration")]
        public long EvalDuration { get; set; }
    }
    private sealed class RerankResponse
    {
        public List<string> RankedIds { get; set; } = [];
    }
}
