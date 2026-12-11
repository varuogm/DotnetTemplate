using FluentValidation;

namespace EmployeeLearning.Application.Endpoints.Employees.ListEmployees;

public sealed class ListEmployeesValidator : AbstractValidator<ListEmployeesQuery>
{
    public ListEmployeesValidator()
    {
        RuleFor(query => query.Offset).GreaterThanOrEqualTo(0);
        RuleFor(query => query.Size)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(100);
    }
}