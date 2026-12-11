using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace EmployeeLearning.Persistence.Configuration;

public sealed class SqliteConnectionFactory(IOptions<DatabaseOptions> options) : ISqliteConnectionFactory
{
    public SqliteConnection CreateConnection() => new(options.Value.ConnectionString);
}