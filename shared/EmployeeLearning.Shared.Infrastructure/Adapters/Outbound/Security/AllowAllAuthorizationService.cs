using EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;

namespace EmployeeLearning.Shared.Infrastructure.Adapters.Outbound.Security;

/// <summary>
/// Template default: no role or policy checks. Swap for a real <see cref="IAuthorizationService"/> implementation.
/// </summary>
public sealed class AllowAllAuthorizationService : IAuthorizationService
{
    public Task EnsureAuthorizedAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}