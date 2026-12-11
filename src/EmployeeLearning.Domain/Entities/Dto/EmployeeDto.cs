using EmployeeLearning.Domain.Entities;

namespace EmployeeLearning.Domain.Entities.Dto;

public sealed class EmployeeDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Department { get; init; } = string.Empty;

    public DateTime CreatedAtUtc { get; init; }

    public static EmployeeDto FromEmployee(Employee employee) => new()
    {
        Id = employee.Id,
        Name = employee.Name,
        Email = employee.Email,
        Department = employee.Department,
        CreatedAtUtc = employee.CreatedAtUtc,
    };
}