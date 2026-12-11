using Dapper;
using Microsoft.Extensions.Options;

namespace EmployeeLearning.Persistence.Configuration;

public sealed class DatabaseInitializer(ISqliteConnectionFactory factory, IOptions<DatabaseOptions> options)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition("""
            CREATE TABLE IF NOT EXISTS Employees (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL,
                Department TEXT NOT NULL,
                CreatedAtUtc TEXT NOT NULL
            );
            """, cancellationToken: cancellationToken));
    }
}