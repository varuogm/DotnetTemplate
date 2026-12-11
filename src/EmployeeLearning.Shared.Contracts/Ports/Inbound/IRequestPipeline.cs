namespace EmployeeLearning.Shared.Contracts.Ports.Inbound;

public interface IRequestPipeline<TRequest, TResponse>
{
    Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next);
}