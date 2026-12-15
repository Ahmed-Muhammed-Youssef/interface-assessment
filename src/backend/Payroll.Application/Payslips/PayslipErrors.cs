using Payroll.SharedKernel.Results;

namespace Payroll.Application.Payslips;

public static class PayslipErrors
{
    public static Error Validation(string message) =>
        Error.Validation("Payslip.Validation", message);
}
