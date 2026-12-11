namespace EmployeeLearning.Application.Endpoints.Employees;

public sealed partial class EmployeeManager
{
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