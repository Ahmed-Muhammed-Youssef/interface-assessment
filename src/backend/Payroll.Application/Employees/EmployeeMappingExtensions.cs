using Payroll.Domain.Employees;

namespace Payroll.Application.Employees;

internal static class EmployeeMappingExtensions
{
    public static EmployeeResponse ToResponse(
        this Employee employee,
        string? jobTitle = null,
        string? department = null)
    {
        return new EmployeeResponse(
            employee.Id,
            employee.FullName,
            employee.Email.Value,
            jobTitle ?? employee.JobTitle?.Title ?? string.Empty,
            department ?? employee.Department?.Name ?? string.Empty,
            employee.HireDate,
            employee.BaseMonthlySalary.Amount,
            employee.Status,
            employee.Allowances
                .Select(a => new PayComponentDto(a.Name, a.Amount.Amount))
                .ToList(),
            employee.Deductions
                .Select(d => new PayComponentDto(d.Name, d.Amount.Amount))
                .ToList(),
            employee.CreatedAtUtc,
            employee.UpdatedAtUtc);
    }
}
