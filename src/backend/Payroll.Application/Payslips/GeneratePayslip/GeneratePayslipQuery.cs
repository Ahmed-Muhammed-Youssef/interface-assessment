namespace Payroll.Application.Payslips.GeneratePayslip;

public sealed record GeneratePayslipQuery(Guid EmployeeId, string? Month);
