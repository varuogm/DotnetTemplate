using FluentValidation;

namespace EmployeeLearning.Application.Endpoints.Employees.DeleteEmployee;

public sealed class DeleteEmployeeValidator : AbstractValidator<DeleteEmployeeCommand>
{
    public DeleteEmployeeValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
    }
}