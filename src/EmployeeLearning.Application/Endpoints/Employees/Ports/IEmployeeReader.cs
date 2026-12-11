using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees.Ports;

public interface IEmployeeReader
{
    Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Employee>> ListAsync(int listOffset, int pageSize, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string emailAddress, CancellationToken cancellationToken = default);
}