using EmployeeLearning.Domain.Entities.Dto;
using EmployeeLearning.Shared.Contracts.Bus;

namespace EmployeeLearning.Application.Endpoints.Employees.ListEmployees;

public sealed class ListEmployeesHandler(IEmployeeManager employeeManager)
    : IRequestHandler<ListEmployeesQuery, ListEmployeesResponse>
{
    public async Task<ListEmployeesResponse> Handle(ListEmployeesQuery request, CancellationToken cancellationToken)
    {
        int pageSize = request.Size <= 0 ? 25 : request.Size;
        int listOffset = Math.Max(0, request.Offset);
        IReadOnlyList<Domain.Entities.Employee> employees =
            await employeeManager.ListAsync(listOffset, pageSize, cancellationToken);

        return new ListEmployeesResponse
        {
            Employees = employees.Select(EmployeeDto.FromEmployee).ToList(),
        };
    }
}