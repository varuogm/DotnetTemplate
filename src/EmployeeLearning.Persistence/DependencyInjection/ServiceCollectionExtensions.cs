using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Persistence.Adapters.Outbound.Employees;
using EmployeeLearning.Persistence.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Persistence.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // SQLite connection + schema bootstrap
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddSingleton<ISqliteConnectionFactory, SqliteConnectionFactory>();
        services.AddSingleton<DatabaseInitializer>();

        // Outbound adapters (implement Application ports)
        services.AddScoped<IEmployeeReader, EmployeeReader>();
        services.AddScoped<IEmployeeWriter, EmployeeWriter>();
        return services;
    }
}