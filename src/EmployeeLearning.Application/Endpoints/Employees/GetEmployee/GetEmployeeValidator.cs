using FluentValidation;

namespace EmployeeLearning.Application.Endpoints.Employees.GetEmployee;

public sealed class GetEmployeeValidator : AbstractValidator<GetEmployeeQuery>
{
    public GetEmployeeValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
    }
}