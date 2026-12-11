using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees.Ports;

public interface IEmployeeCache
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task SetAsync(Employee employee, CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);

    Task InvalidateListAsync(CancellationToken cancellationToken = default);
}