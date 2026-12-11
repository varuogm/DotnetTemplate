namespace EmployeeLearning.Persistence.Adapters.Outbound.Employees;

internal static partial class EmployeeQueries
{
    internal const string Insert = """
        INSERT INTO Employees (Id, Name, Email, Department, CreatedAtUtc)
        VALUES (@Id, @Name, @Email, @Department, @CreatedAtUtc);
        """;

    internal const string SelectById = """
        SELECT Id, Name, Email, Department, CreatedAtUtc
        FROM Employees WHERE Id = @Id;
        """;

    internal const string SelectList = """
        SELECT Id, Name, Email, Department, CreatedAtUtc
        FROM Employees
        ORDER BY CreatedAtUtc DESC
        LIMIT @Size OFFSET @Offset;
        """;

    internal const string Delete = "DELETE FROM Employees WHERE Id = @Id;";

    internal const string CountByEmail = "SELECT COUNT(1) FROM Employees WHERE Email = @Email;";
}