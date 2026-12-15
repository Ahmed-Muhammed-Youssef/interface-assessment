using Payroll.Domain.Employees.Enums;

namespace Payroll.Application.Employees;

public sealed record PayComponentDto(string Name, decimal Amount);

public sealed record EmployeeResponse(
    Guid Id,
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status,
    IReadOnlyList<PayComponentDto> Allowances,
    IReadOnlyList<PayComponentDto> Deductions,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
