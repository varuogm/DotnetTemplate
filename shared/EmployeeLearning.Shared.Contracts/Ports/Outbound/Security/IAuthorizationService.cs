namespace EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;

public interface IAuthorizationService
{
    Task EnsureAuthorizedAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default);
}