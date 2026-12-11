using Dapper;
using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Domain.Entities;
using EmployeeLearning.Persistence.Configuration;

namespace EmployeeLearning.Persistence.Adapters.Outbound.Employees;

public sealed class EmployeeReader(ISqliteConnectionFactory sqliteConnectionFactory) : IEmployeeReader
{
    public async Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        await using var sqliteConnection = sqliteConnectionFactory.CreateConnection();
        var databaseRecord = await sqliteConnection.QuerySingleOrDefaultAsync<EmployeeDatabaseRecord>(
            new CommandDefinition(
                EmployeeQueries.SelectById,
                new { Id = employeeId.ToString() },
                cancellationToken: cancellationToken));

        return databaseRecord?.ToEmployee();
    }

    public async Task<IReadOnlyList<Employee>> ListAsync(
        int listOffset,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var sqliteConnection = sqliteConnectionFactory.CreateConnection();
        IEnumerable<EmployeeDatabaseRecord> databaseRecords = await sqliteConnection.QueryAsync<EmployeeDatabaseRecord>(
            new CommandDefinition(
                EmployeeQueries.SelectList,
                new { Offset = listOffset, Size = pageSize },
                cancellationToken: cancellationToken));

        return databaseRecords.Select(record => record.ToEmployee()).ToList();
    }

    public async Task<bool> ExistsByEmailAsync(string emailAddress, CancellationToken cancellationToken = default)
    {
        await using var sqliteConnection = sqliteConnectionFactory.CreateConnection();
        int matchingCount = await sqliteConnection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                EmployeeQueries.CountByEmail,
                new { Email = emailAddress },
                cancellationToken: cancellationToken));

        return matchingCount > 0;
    }

    private sealed class EmployeeDatabaseRecord
    {
        public string Id { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public string Department { get; init; } = string.Empty;

        public string CreatedAtUtc { get; init; } = string.Empty;

        public Employee ToEmployee() => new()
        {
            Id = Guid.Parse(Id),
            Name = Name,
            Email = Email,
            Department = Department,
            CreatedAtUtc = DateTime.Parse(
                CreatedAtUtc,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind),
        };
    }
}