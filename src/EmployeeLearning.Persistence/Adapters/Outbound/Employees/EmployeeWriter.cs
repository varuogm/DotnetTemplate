using Dapper;
using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Domain.Entities;
using EmployeeLearning.Persistence.Configuration;

namespace EmployeeLearning.Persistence.Adapters.Outbound.Employees;

public sealed class EmployeeWriter(ISqliteConnectionFactory factory) : IEmployeeWriter
{
    public async Task<Employee> InsertAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await using var connection = factory.CreateConnection();
        await connection.ExecuteAsync(
            new CommandDefinition(EmployeeQueries.Insert, new
            {
                Id = employee.Id.ToString(),
                employee.Name,
                employee.Email,
                employee.Department,
                CreatedAtUtc = employee.CreatedAtUtc.ToString("O"),
            }, cancellationToken: cancellationToken));
        return employee;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = factory.CreateConnection();
        int affected = await connection.ExecuteAsync(
            new CommandDefinition(EmployeeQueries.Delete, new { Id = id.ToString() }, cancellationToken: cancellationToken));
        return affected > 0;
    }
}