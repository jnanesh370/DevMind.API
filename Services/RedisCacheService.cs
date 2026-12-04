using StackExchange.Redis;

namespace DevMind.API.Services;

public sealed class RedisCacheService
{
    private readonly IDatabase _database;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task SetAsync(
        string key,
        string value,
        TimeSpan? expiry = null)
    {
        await _database.StringSetAsync(key, value);

        if (expiry.HasValue)
        {
            await _database.KeyExpireAsync(key, expiry.Value);
        }
    }

    public async Task<string?> GetAsync(string key)
    {
        var value = await _database.StringGetAsync(key);

        return value.HasValue ? value.ToString() : null;
    }

    public async Task DeleteAsync(string key)
    {
        await _database.KeyDeleteAsync(key);
    }
}