using EmployeeLearning.Shared.Domain.Cache;

namespace EmployeeLearning.Shared.Contracts.Ports.Outbound.Cache;

public interface ICache
{
    Task<T?> GetAsync<T>(string key, CacheEntryOptions? options = null, CancellationToken cancellationToken = default);

    Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        CacheEntryOptions? options = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default);

    Task SetAsync<T>(
        string key,
        T value,
        CacheEntryOptions? options = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CacheEntryOptions? options = null, CancellationToken cancellationToken = default);

    Task RemoveByTagAsync(string tag, CacheEntryOptions? options = null, CancellationToken cancellationToken = default);
}