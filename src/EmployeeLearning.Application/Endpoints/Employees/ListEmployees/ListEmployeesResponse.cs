using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.ListEmployees;

public sealed class ListEmployeesResponse : BaseResponse
{
    public IReadOnlyList<EmployeeDto> Employees { get; init; } = [];
}