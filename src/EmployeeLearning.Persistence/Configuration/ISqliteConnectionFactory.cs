using Microsoft.Data.Sqlite;

namespace EmployeeLearning.Persistence.Configuration;

public interface ISqliteConnectionFactory
{
    SqliteConnection CreateConnection();
}