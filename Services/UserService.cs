using UserSessionApp.Api.Models;
using UserSessionApp.Api.Repositories;

namespace UserSessionApp.Api.Services;

public class UserService
{
    private readonly UserRepository userRepository;
    private readonly CacheService cacheService;

    public UserService(UserRepository repository, CacheService cache)
    {
        userRepository = repository;
        cacheService = cache;
    }

    public async Task<User?> LoginAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;

        var user = await cacheService.GetUserFromRedisCache(email);
        if (user != null)
        {
            user.LastAccess = DateTime.UtcNow;
            await cacheService.SaveUserToRedisCache(user, TimeSpan.FromMinutes(15));
            return user;
        }

        user = await userRepository.GetUserByEmailAsync(email);
        if (user == null) return null;

        user.LastAccess = DateTime.UtcNow;

        await cacheService.SaveUserToRedisCache(user, TimeSpan.FromMinutes(15));

        return user;
    }
}
