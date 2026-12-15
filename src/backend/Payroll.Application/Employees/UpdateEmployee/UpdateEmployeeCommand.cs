using Payroll.Domain.Employees.Enums;

namespace Payroll.Application.Employees.UpdateEmployee;

public sealed record UpdateEmployeeCommand(
    Guid Id,
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus? Status = null,
    string? ClientTimeZoneId = null,
    IReadOnlyList<PayComponentDto>? Allowances = null,
    IReadOnlyList<PayComponentDto>? Deductions = null);
