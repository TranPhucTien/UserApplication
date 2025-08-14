using StackExchange.Redis;
using UserApplication.Configuration;

namespace UserApplication;

public static class Config
{
    public static void AddRedisCache(this IServiceCollection services,
        IConfiguration configuration)
    {
        var redisConfig = new RedisConfiguration();
        configuration.GetSection(RedisConfiguration.ConfigName).Bind(redisConfig);

        if (!redisConfig.Enabled)
        {
            return;
        }

        if (redisConfig.Enabled && redisConfig.ConnectionString == null)
        {
            throw new ArgumentNullException(nameof(redisConfig.ConnectionString));
        }

        // DI
        services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfig.ConnectionString!));

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConfig.ConnectionString;
        });

        services.AddSingleton<IResponseCacheService, ResponseCacheService>();
    }
}