using EmployeeLearning.Shared.Contracts.Ports.Outbound.Cache;
using EmployeeLearning.Shared.Infrastructure.Adapters.Outbound.Cache;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace EmployeeLearning.Shared.Infrastructure.Configuration.Cache;

public static class CacheServiceCollectionExtensions
{
    public static IServiceCollection AddHybridFusionCache(this IServiceCollection services, IConfiguration configuration)
    {
        bool enabled = configuration.GetValue("Cache:Enabled", false);
        string redisConfig = configuration["Cache:Redis:Configuration"] ?? "localhost:6379";
        TimeSpan defaultDuration = configuration.GetValue("Cache:FusionCache:DefaultDuration", TimeSpan.FromMinutes(5));

        services.AddMemoryCache();
        services.AddSingleton<ICache, FusionCacheAdapter>();

        if (enabled)
        {
            services.AddStackExchangeRedisCache(o =>
            {
                o.Configuration = redisConfig;
                o.InstanceName = configuration["Cache:Redis:InstanceName"] ?? "employee-learning:";
            });
        }

        IFusionCacheBuilder fusion = services
            .AddFusionCache()
            .WithDefaultEntryOptions(o => o.Duration = defaultDuration)
            .WithSerializer(new FusionCacheSystemTextJsonSerializer());

        if (enabled)
        {
            fusion.WithRegisteredDistributedCache();
        }

        return services;
    }
}