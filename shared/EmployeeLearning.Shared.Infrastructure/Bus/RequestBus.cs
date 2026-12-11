using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeLearning.Shared.Infrastructure.Bus;

public sealed class RequestBus(IServiceProvider provider) : IRequestBus
{
    public async Task<TResponse> Send<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : IRequest<TResponse>
    {
        var handler = provider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        var pipelines = provider
            .GetServices<IRequestPipeline<TRequest, TResponse>>()
            .Reverse()
            .ToList();

        Func<Task<TResponse>> next = () => handler.Handle(request, cancellationToken);

        foreach (var pipeline in pipelines)
        {
            var current = next;
            next = () => pipeline.Invoke(request, current);
        }

        return await next();
    }
}