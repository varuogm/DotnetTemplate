using EmployeeLearning.Shared.Contracts.Common;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Inbound.HttpMethods;

namespace EmployeeLearning.Application.Endpoints.Employees.CreateEmployee;

public sealed class CreateEmployeeCommand : IHttpRequest<CreateEmployeeResponse>, IPostRequest
{


    //no change
    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Department { get; init; } = string.Empty;

    public string Route => "/employees";

    public ParameterSource ParameterSource => ParameterSource.Body;

    public IReadOnlyCollection<int> PossibleResponseCodes { get; } = [201, 400];
}