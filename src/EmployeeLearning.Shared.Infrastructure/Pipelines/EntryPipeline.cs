using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Shared.Infrastructure.Pipelines;

public sealed class EntryPipeline<TRequest, TResponse>(
    ILogger<EntryPipeline<TRequest, TResponse>> logger,
    IHttpContextAccessor httpContextAccessor) : IRequestPipeline<TRequest, TResponse>
{
    public async Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next)
    {
        HttpContext? ctx = httpContextAccessor.HttpContext;
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Request {Method} {Path} {RequestType}",
                ctx?.Request.Method,
                ctx?.Request.Path,
                typeof(TRequest).Name);
        }

        return await next();
    }
}