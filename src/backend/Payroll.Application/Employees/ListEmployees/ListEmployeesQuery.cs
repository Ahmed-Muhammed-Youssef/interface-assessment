using Payroll.Domain.Employees.Enums;

namespace Payroll.Application.Employees.ListEmployees;

public sealed record ListEmployeesQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    EmployeeStatus? Status = null,
    string? Department = null);
