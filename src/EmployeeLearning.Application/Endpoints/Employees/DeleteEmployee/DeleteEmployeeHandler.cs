using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Domain;

namespace EmployeeLearning.Application.Endpoints.Employees.DeleteEmployee;

public sealed class DeleteEmployeeHandler(IEmployeeManager employeeManager)
    : IRequestHandler<DeleteEmployeeCommand, EmptyResponse>
{
    public async Task<EmptyResponse> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        bool wasDeleted = await employeeManager.DeleteAsync(request.Id, cancellationToken);
        if (!wasDeleted)
        {
            throw new HttpError(System.Net.HttpStatusCode.NotFound, "not_found", $"Employee {request.Id} was not found.");
        }

        return new EmptyResponse();
    }
}