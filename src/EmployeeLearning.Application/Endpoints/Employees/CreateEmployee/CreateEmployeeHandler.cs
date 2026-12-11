using EmployeeLearning.Application.Endpoints.Employees;
using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Contracts.Bus;

namespace EmployeeLearning.Application.Endpoints.Employees.CreateEmployee;

public sealed class CreateEmployeeHandler(IEmployeeManager employeeManager)
    : IRequestHandler<CreateEmployeeCommand, CreateEmployeeResponse>
{
    public async Task<CreateEmployeeResponse> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var newEmployeeDetails = new CreateEmployeeDetails(request.Name, request.Email, request.Department);
        var createdEmployee = await employeeManager.CreateAsync(newEmployeeDetails, cancellationToken);
        return new CreateEmployeeResponse { Employee = EmployeeDto.FromEmployee(createdEmployee) };
    }
}