using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Infrastructure.Bus;
using EmployeeLearning.Shared.Infrastructure.Pipelines;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Shared.Infrastructure.DependencyInjection;

public static class PipelineServiceCollectionExtensions
{
    public static IServiceCollection AddRequestBusAndPipelines(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IRequestBus, RequestBus>();
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(EntryPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(NoContentPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(ValidationPipeline<,>));
        return services;
    }
}