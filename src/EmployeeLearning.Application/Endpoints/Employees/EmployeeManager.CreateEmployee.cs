using System.Net;
using EmployeeLearning.Domain.Entities;
using EmployeeLearning.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Application.Endpoints.Employees;

public sealed partial class EmployeeManager
{
    public async Task<Employee> CreateAsync(
        CreateEmployeeDetails newEmployeeDetails,
        CancellationToken cancellationToken = default)
    {
        bool emailAlreadyUsed = await employeeReader.ExistsByEmailAsync(
            newEmployeeDetails.Email,
            cancellationToken);

        if (emailAlreadyUsed)
        {
            throw new HttpError(
                HttpStatusCode.Conflict,
                "duplicate_email",
                $"An employee with email '{newEmployeeDetails.Email}' already exists.");
        }

        var employeeToPersist = new Employee
        {
            Id = Guid.NewGuid(),
            Name = newEmployeeDetails.Name,
            Email = newEmployeeDetails.Email,
            Department = newEmployeeDetails.Department,
            CreatedAtUtc = DateTime.UtcNow,
        };

        Employee persistedEmployee = await employeeWriter.InsertAsync(employeeToPersist, cancellationToken);
        await employeeCache.SetAsync(persistedEmployee, cancellationToken);
        await employeeCache.InvalidateListAsync(cancellationToken);
        logger.LogInformation("Created employee {EmployeeId}", persistedEmployee.Id);
        return persistedEmployee;
    }
}