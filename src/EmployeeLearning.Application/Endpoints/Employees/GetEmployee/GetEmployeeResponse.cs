using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.GetEmployee;

public sealed class GetEmployeeResponse : BaseResponse
{
    public EmployeeDto? Employee { get; init; }
}