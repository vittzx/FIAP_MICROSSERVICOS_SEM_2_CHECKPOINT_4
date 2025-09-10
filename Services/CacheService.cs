using StackExchange.Redis;
using System.Text.Json;
using UserSessionApp.Api.Models;

namespace UserSessionApp.Api.Services;

public class CacheService
{
    private readonly IDatabase _redis;

    public CacheService(IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    public async Task<User?> GetUserFromRedisCache(string email)
    {
        var data = await _redis.StringGetAsync(email);
        if (data.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<User>(data!);
    }

    public async Task SaveUserToRedisCache(User user, TimeSpan expiration)
    {
        var data = JsonSerializer.Serialize(user);
        await _redis.StringSetAsync(user.Email, data, expiration);
    }
}
