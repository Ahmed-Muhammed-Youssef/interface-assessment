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
            employee.CreatedAtUtc,
            employee.UpdatedAtUtc);
    }
}
