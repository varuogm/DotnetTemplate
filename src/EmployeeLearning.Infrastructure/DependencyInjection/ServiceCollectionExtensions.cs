using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Infrastructure.Adapters.Outbound.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Module cache adapter → shared ICache (FusionCache) in Shared.Infrastructure
        services.AddScoped<IEmployeeCache, EmployeeCache>();
        return services;
    }
}