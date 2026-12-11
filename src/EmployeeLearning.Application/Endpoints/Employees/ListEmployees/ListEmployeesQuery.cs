using EmployeeLearning.Shared.Contracts.Common;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Inbound.HttpMethods;

namespace EmployeeLearning.Application.Endpoints.Employees.ListEmployees;

public sealed class ListEmployeesQuery : IHttpRequest<ListEmployeesResponse>, IGetRequest
{
    public int Offset { get; init; }

    public int Size { get; init; } = 25;

    public string Route => "/employees";

    public ParameterSource ParameterSource => ParameterSource.Query;

    public IReadOnlyCollection<int> PossibleResponseCodes { get; } = [200];
}