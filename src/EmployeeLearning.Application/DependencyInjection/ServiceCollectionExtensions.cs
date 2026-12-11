using EmployeeLearning.Application.Endpoints.Employees;
using EmployeeLearning.Shared.Contracts.Bus;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
    {
        // Inbound managers (orchestration)
        services.AddScoped<IEmployeeManager, EmployeeManager>();

        // CQRS handlers — register every IRequestHandler<,> in this assembly
        var assembly = typeof(AssemblyMarker).Assembly;

        foreach (var handlerType in assembly.GetTypes()
                     .Where(t => t is { IsClass: true, IsAbstract: false })
                     .Where(t => t.GetInterfaces().Any(i =>
                         i.IsGenericType &&
                         i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))))
        {
            foreach (var iface in handlerType.GetInterfaces()
                         .Where(i => i.IsGenericType &&
                                     i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)))
            {
                services.AddScoped(iface, handlerType);
            }
        }

        // FluentValidation — consumed by ValidationPipeline on IRequestBus
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        return services;
    }
}