using Payroll.Domain.Employees.Enums;

namespace Payroll.Api.Employees;

public sealed record CreateEmployeeRequest(
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status = EmployeeStatus.Active);

public sealed record UpdateEmployeeRequest(
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus? Status = null);
