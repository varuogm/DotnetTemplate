using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees;

public sealed partial class EmployeeManager
{
    public async Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        Employee? cachedEmployee = await employeeCache.GetByIdAsync(employeeId, cancellationToken);
        if (cachedEmployee is not null)
        {
            return cachedEmployee;
        }

        Employee? employeeFromDatabase = await employeeReader.GetByIdAsync(employeeId, cancellationToken);
        if (employeeFromDatabase is not null)
        {
            await employeeCache.SetAsync(employeeFromDatabase, cancellationToken);
        }

        return employeeFromDatabase;
    }
}