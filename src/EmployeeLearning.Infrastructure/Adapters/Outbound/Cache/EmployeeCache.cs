using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Domain.Entities;
using EmployeeLearning.Shared.Contracts.Ports.Outbound.Cache;
using EmployeeLearning.Shared.Domain.Cache;
using Microsoft.Extensions.Configuration;

namespace EmployeeLearning.Infrastructure.Adapters.Outbound.Cache;

public sealed class EmployeeCache(ICache cache, IConfiguration configuration) : IEmployeeCache
{
    private const string ListTag = "employees:list";

    private TimeSpan Duration =>
        configuration.GetValue("Cache:FusionCache:DefaultDuration", TimeSpan.FromMinutes(5));

    private static string Key(Guid id) => $"employee:{id}";

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => cache.GetAsync<Employee>(Key(id), cancellationToken: cancellationToken);

    public Task SetAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        var options = new CacheEntryOptions { Duration = Duration };
        return cache.SetAsync(Key(employee.Id), employee, options, [ListTag], cancellationToken);
    }

    public Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        => cache.RemoveAsync(Key(id), cancellationToken: cancellationToken);

    public Task InvalidateListAsync(CancellationToken cancellationToken = default)
        => cache.RemoveByTagAsync(ListTag, cancellationToken: cancellationToken);
}