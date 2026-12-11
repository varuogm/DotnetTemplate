using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees;

public sealed partial class EmployeeManager
{
    public Task<IReadOnlyList<Employee>> ListAsync(
        int listOffset,
        int pageSize,
        CancellationToken cancellationToken = default)
        => employeeReader.ListAsync(listOffset, pageSize, cancellationToken);
}