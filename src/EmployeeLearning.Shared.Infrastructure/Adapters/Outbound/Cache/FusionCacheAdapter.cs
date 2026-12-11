using EmployeeLearning.Shared.Contracts.Ports.Outbound.Cache;
using EmployeeLearning.Shared.Domain.Cache;
using Microsoft.Extensions.Logging;
using ZiggyCreatures.Caching.Fusion;

namespace EmployeeLearning.Shared.Infrastructure.Adapters.Outbound.Cache;

public sealed class FusionCacheAdapter(IFusionCache fusionCache, ILogger<FusionCacheAdapter> logger) : ICache
{
    public async Task<T?> GetAsync<T>(string key, CacheEntryOptions? options = null, CancellationToken cancellationToken = default)
    {
        MaybeValue<T> result = await fusionCache.TryGetAsync<T>(
            key,
            ToFusionOptions(options),
            cancellationToken);

        if (result.HasValue)
        {
            logger.LogDebug("Cache hit {Key}", key);
            return result.Value;
        }

        logger.LogDebug("Cache miss {Key}", key);
        return default;
    }

    public async Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        CacheEntryOptions? options = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(factory);

        return await fusionCache.GetOrSetAsync<T>(
            key,
            async (_, ct) => await factory(ct),
            default,
            ToFusionOptions(options),
            tags,
            cancellationToken);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        CacheEntryOptions? options = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        await fusionCache.SetAsync(key, value, ToFusionOptions(options), tags, cancellationToken);
    }

    public async Task RemoveAsync(string key, CacheEntryOptions? options = null, CancellationToken cancellationToken = default)
    {
        await fusionCache.RemoveAsync(key, ToFusionOptions(options), cancellationToken);
    }

    public async Task RemoveByTagAsync(string tag, CacheEntryOptions? options = null, CancellationToken cancellationToken = default)
    {
        await fusionCache.RemoveByTagAsync(tag, ToFusionOptions(options), cancellationToken);
    }

    private static FusionCacheEntryOptions? ToFusionOptions(CacheEntryOptions? options)
        => options?.Duration is { } d ? new FusionCacheEntryOptions { Duration = d } : null;
}