namespace EmployeeLearning.Domain.Entities;

public sealed class Employee
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}