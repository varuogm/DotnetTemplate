namespace EmployeeLearning.Shared.Contracts.Bus;

public interface IRequestBus
{
    Task<TResponse> Send<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken = default)
        where TRequest : IRequest<TResponse>;
}