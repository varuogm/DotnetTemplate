using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees;

public interface IEmployeeManager
{
    Task<Employee> CreateAsync(CreateEmployeeDetails newEmployeeDetails, CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Employee>> ListAsync(int listOffset, int pageSize, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid employeeId, CancellationToken cancellationToken = default);
}