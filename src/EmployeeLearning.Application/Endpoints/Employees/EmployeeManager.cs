using System.Net;
using EmployeeLearning.Application.Endpoints.Employees.Ports;
using EmployeeLearning.Domain.Entities;
using EmployeeLearning.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Application.Endpoints.Employees;

/// <summary>
/// Inbound manager for employee use-cases. Handlers call here; this type calls outbound ports only.
/// </summary>
public sealed class EmployeeManager(
    IEmployeeReader employeeReader,
    IEmployeeWriter employeeWriter,
    IEmployeeCache employeeCache,
    ILogger<EmployeeManager> logger) : IEmployeeManager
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

    public async Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        Employee? cachedEmployee = await employeeCache.GetByIdAsync(employeeId, cancellationToken);
        if (cachedEmployee is not null)
        {
            return cachedEmployee;
        }

        Employee? employeeFromDatabase = await employeeReader.GetByIdAsync(employeeId, cancellationToken);
        if (employeeFromDatabase is not null)
        {
            await employeeCache.SetAsync(employeeFromDatabase, cancellationToken);
        }

        return employeeFromDatabase;
    }

    public Task<IReadOnlyList<Employee>> ListAsync(
        int listOffset,
        int pageSize,
        CancellationToken cancellationToken = default)
        => employeeReader.ListAsync(listOffset, pageSize, cancellationToken);

    public async Task<bool> DeleteAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        bool wasDeleted = await employeeWriter.DeleteAsync(employeeId, cancellationToken);
        if (wasDeleted)
        {
            await employeeCache.RemoveAsync(employeeId, cancellationToken);
            await employeeCache.InvalidateListAsync(cancellationToken);
        }

        return wasDeleted;
    }
}