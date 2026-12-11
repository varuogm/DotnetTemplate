using EmployeeLearning.Application.Endpoints.Employees.Ports;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Application.Endpoints.Employees;

public sealed partial class EmployeeManager(
    IEmployeeReader employeeReader,
    IEmployeeWriter employeeWriter,
    IEmployeeCache employeeCache,
    ILogger<EmployeeManager> logger) : IEmployeeManager;