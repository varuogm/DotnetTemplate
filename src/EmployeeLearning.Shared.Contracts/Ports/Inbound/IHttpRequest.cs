using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Contracts.Common;

namespace EmployeeLearning.Shared.Contracts.Ports.Inbound;

public interface IHttpRequest<TResponse> : IRequest<TResponse>
{
    string Route { get; }

    ParameterSource ParameterSource { get; }

    IReadOnlyCollection<int> PossibleResponseCodes => [200];
}