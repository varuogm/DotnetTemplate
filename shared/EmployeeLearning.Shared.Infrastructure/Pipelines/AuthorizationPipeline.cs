using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;

namespace EmployeeLearning.Shared.Infrastructure.Pipelines;

public sealed class AuthorizationPipeline<TRequest, TResponse>(
    IAuthorizationService authorizationService) : IRequestPipeline<TRequest, TResponse>
    where TResponse : class, new()
{
    public async Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next)
    {
        if (request is not IAllowAnonymousRequest)
        {
            await authorizationService.EnsureAuthorizedAsync(request);
        }

        return await next();
    }
}