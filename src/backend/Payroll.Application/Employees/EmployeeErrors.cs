using Payroll.SharedKernel.Results;

namespace Payroll.Application.Employees;

public static class EmployeeErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Employee.NotFound", $"Employee '{id}' was not found.");

    public static Error DuplicateEmail(string email) =>
        Error.Conflict("Employee.DuplicateEmail", $"An employee with email '{email}' already exists.");

    public static Error Validation(string message) =>
        Error.Validation("Employee.Validation", message);
}
