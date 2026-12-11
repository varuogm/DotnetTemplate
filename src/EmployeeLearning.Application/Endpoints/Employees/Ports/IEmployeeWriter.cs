using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Application.Endpoints.Employees.Ports;

public interface IEmployeeWriter
{
    Task<Employee> InsertAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}