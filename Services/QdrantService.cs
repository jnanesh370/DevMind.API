
using System.Net.Http.Json;

namespace DevMind.API.Services;

public sealed class QdrantService(HttpClient httpClient)
{
    public async Task<string> GetHealthAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("/", cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task UpsertPointAsync(
    Guid id,
    float[] vector,
    string text,
    string documentId,
    string fileName,
    int chunkIndex,
    CancellationToken cancellationToken = default)
    {
        var request = new
        {
            points = new[]
            {
            new
            {
                id,
                vector,
                payload = new
                {
                    text,
                    documentId,
                    fileName,
                    chunkIndex
                }
            }
        }
        };

        using var response = await httpClient.PutAsJsonAsync(
            "/collections/devmind_knowledge/points?wait=true",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<string> SearchAsync(
        float[] vector,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> SearchByFileNameAsync(
        float[] vector,
        int limit,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            filter = new
            {
                must = new[]
                {
                new
                {
                    key = "fileName",
                    match = new
                    {
                        value = fileName
                    }
                }
            }
            },
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> SearchByDocumentIdAsync(
        float[] vector,
        int limit,
        string documentId,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            filter = new
            {
                must = new[]
                {
                new
                {
                    key = "documentId",
                    match = new
                    {
                        value = documentId
                    }
                }
            }
            },
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }
    public async Task<string> SearchByDocumentAndFileAsync(
        float[] vector,
        int limit,
        string documentId,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            filter = new
            {
                must = new object[]
                {
                new
                {
                    key = "documentId",
                    match = new { value = documentId }
                },
                new
                {
                    key = "fileName",
                    match = new { value = fileName }
                }
                }
            },
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> SearchByKeywordAsync(
        string keyword,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            limit,
            filter = new
            {
                must = new[]
                {
                new
                {
                    key = "text",
                    match = new
                    {
                        text = keyword
                    }
                }
            }
            },
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/scroll",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task<string> SearchUserMemoriesAsync(
        float[] vector,
        string userId,
        int limit = 5,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            filter = new
            {
                must = new object[]
                {
                new
                {
                    key = "userId",
                    match = new { value = userId }
                },
                new
                {
                    key = "memoryType",
                    match = new { value = "long-term" }
                }
                }
            },
            with_payload = true,
            with_vector = false
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_knowledge/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    public async Task UpsertUserMemoryAsync(
        Guid id,
        float[] vector,
        string userId,
        string content,
        DateTime createdAt,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            points = new[]
            {
            new
            {
                id,
                vector,
                payload = new
                {
                    userId,
                    text = content,
                    memoryType = "long-term",
                    createdAt
                }
            }
        }
        };

        using var response = await httpClient.PutAsJsonAsync(
            "/collections/devmind_knowledge/points?wait=true",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
    public async Task UpsertCacheAsync(
    Guid id,
    float[] vector,
    string question,
    string answer,
    DateTime createdAt,
    CancellationToken cancellationToken = default)
    {
        var request = new
        {
            points = new[]
            {
            new
            {
                id,
                vector,
                payload = new
                {
                    question,
                    answer,
                    createdAt,
                    cacheType = "semantic"
                }
            }
        }
        };

        using var response = await httpClient.PutAsJsonAsync(
            "/collections/devmind_cache/points?wait=true",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
    public async Task<string> SearchCacheAsync(
    float[] vector,
    int limit = 1,
    CancellationToken cancellationToken = default)
    {
        var request = new
        {
            query = vector,
            limit,
            with_payload = true,
            with_vector = false,
            filter = new
            {
                must = new object[]
                {
                new
                {
                    key = "cacheType",
                    match = new { value = "semantic" }
                }
                }
            }
        };

        using var response = await httpClient.PostAsJsonAsync(
            "/collections/devmind_cache/points/query",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
