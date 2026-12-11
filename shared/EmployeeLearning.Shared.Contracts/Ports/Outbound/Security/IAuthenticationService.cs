namespace EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;

public interface IAuthenticationService
{
    Task EnsureAuthenticatedAsync(CancellationToken cancellationToken = default);
}