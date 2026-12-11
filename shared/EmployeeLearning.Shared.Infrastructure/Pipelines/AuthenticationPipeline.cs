using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;

namespace EmployeeLearning.Shared.Infrastructure.Pipelines;

public sealed class AuthenticationPipeline<TRequest, TResponse>(
    IAuthenticationService authenticationService) : IRequestPipeline<TRequest, TResponse>
    where TResponse : class, new()
{
    public async Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next)
    {
        if (request is not IAllowAnonymousRequest)
        {
            await authenticationService.EnsureAuthenticatedAsync();
        }

        return await next();
    }
}