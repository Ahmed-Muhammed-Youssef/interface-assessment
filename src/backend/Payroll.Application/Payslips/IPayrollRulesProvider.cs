using Payroll.Domain.Payslips.ValueObjects;

namespace Payroll.Application.Payslips;

public interface IPayrollRulesProvider
{
    PayrollRules GetCurrentRules();
}
