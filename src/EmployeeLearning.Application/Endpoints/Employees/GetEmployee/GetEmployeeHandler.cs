using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.GetEmployee;

public sealed class GetEmployeeHandler(IEmployeeManager employeeManager)
    : IRequestHandler<GetEmployeeQuery, GetEmployeeResponse>
{
    public async Task<GetEmployeeResponse> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        var employee = await employeeManager.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
        {
            throw new HttpError(System.Net.HttpStatusCode.NotFound, "not_found", $"Employee {request.Id} was not found.");
        }

        return new GetEmployeeResponse { Employee = EmployeeDto.FromEmployee(employee) };
    }
}