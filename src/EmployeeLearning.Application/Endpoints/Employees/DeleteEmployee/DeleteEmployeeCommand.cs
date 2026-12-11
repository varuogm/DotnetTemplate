using EmployeeLearning.Shared.Contracts.Common;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Inbound.HttpMethods;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.DeleteEmployee;

public sealed class DeleteEmployeeCommand : IHttpRequest<EmptyResponse>, IDeleteRequest
{
    public Guid Id { get; init; }

    public string Route => "/employees/{Id}";

    public ParameterSource ParameterSource => ParameterSource.Path;

    public IReadOnlyCollection<int> PossibleResponseCodes { get; } = [204, 404];
}