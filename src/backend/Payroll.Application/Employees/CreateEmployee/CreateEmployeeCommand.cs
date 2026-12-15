using Payroll.Domain.Employees.Enums;

namespace Payroll.Application.Employees.CreateEmployee;

public sealed record CreateEmployeeCommand(
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status = EmployeeStatus.Active,
    string? ClientTimeZoneId = null,
    IReadOnlyList<PayComponentDto>? Allowances = null,
    IReadOnlyList<PayComponentDto>? Deductions = null);
