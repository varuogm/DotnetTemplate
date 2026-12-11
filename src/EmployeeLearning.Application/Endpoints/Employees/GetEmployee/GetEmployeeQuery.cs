using EmployeeLearning.Shared.Contracts.Common;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Inbound.HttpMethods;

namespace EmployeeLearning.Application.Endpoints.Employees.GetEmployee;

public sealed class GetEmployeeQuery : IHttpRequest<GetEmployeeResponse>, IGetRequest
{
    public Guid Id { get; init; }

    public string Route => "/employees/{Id}";

    public ParameterSource ParameterSource => ParameterSource.Path;

    public IReadOnlyCollection<int> PossibleResponseCodes { get; } = [200, 404];
}