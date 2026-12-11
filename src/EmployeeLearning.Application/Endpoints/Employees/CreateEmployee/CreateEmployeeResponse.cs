using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.CreateEmployee;

public sealed class CreateEmployeeResponse : BaseResponse
{
    public EmployeeDto? Employee { get; init; }
}