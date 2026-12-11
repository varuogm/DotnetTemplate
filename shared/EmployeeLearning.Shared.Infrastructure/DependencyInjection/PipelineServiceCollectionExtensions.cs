using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;
using EmployeeLearning.Shared.Infrastructure.Adapters.Outbound.Security;
using EmployeeLearning.Shared.Infrastructure.Bus;
using EmployeeLearning.Shared.Infrastructure.Pipelines;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Shared.Infrastructure.DependencyInjection;

public static class PipelineServiceCollectionExtensions
{
    public static IServiceCollection AddRequestBusAndPipelines(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<IAuthenticationService, AuthTokenAuthenticationService>();
        services.AddScoped<IAuthorizationService, AllowAllAuthorizationService>();

        // IRequestBus replaces MediatR; pipelines wrap handlers (RequestBus reverses registration order)
        services.AddScoped<IRequestBus, RequestBus>();
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(EntryPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(AuthenticationPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(AuthorizationPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(ValidationPipeline<,>));
        services.AddScoped(typeof(IRequestPipeline<,>), typeof(NoContentPipeline<,>));
        return services;
    }
}