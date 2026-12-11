using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Shared.Infrastructure.Pipelines;

public sealed class NoContentPipeline<TRequest, TResponse>(
    ILogger<NoContentPipeline<TRequest, TResponse>> logger,
    IHttpContextAccessor httpContextAccessor) : IRequestPipeline<TRequest, TResponse>
{
    public async Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next)
    {
        TResponse response = await next();
        HttpContext? ctx = httpContextAccessor.HttpContext;

        if (ctx?.Response.StatusCode == StatusCodes.Status200OK
            && response is EmptyResponse
            && response is BaseResponse { ResponseStatus: null })
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug("Empty response — setting 204");
            }

            ctx.Response.StatusCode = StatusCodes.Status204NoContent;
        }

        return response;
    }
}