using Payroll.Application.Employees;
using Payroll.Domain.Employees.Repositories;
using Payroll.Domain.Payslips;
using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.Results;

namespace Payroll.Application.Payslips.GeneratePayslip;

public sealed class GeneratePayslipHandler(
    IEmployeeRepository employeeRepository,
    IPayrollRulesProvider payrollRulesProvider)
{
    public async Task<Result<PayslipResponse>> HandleAsync(
        GeneratePayslipQuery query,
        CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(query.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return EmployeeErrors.NotFound(query.EmployeeId);
        }

        try
        {
            var period = PayPeriod.Parse(query.Month);
            var rules = payrollRulesProvider.GetCurrentRules();
            var payslip = Payslip.Generate(employee, period, rules);

            return new PayslipResponse(
                payslip.Id,
                payslip.EmployeeId,
                payslip.FullName,
                payslip.Email,
                payslip.Department,
                payslip.JobTitle,
                payslip.Period.ToString(),
                payslip.BaseMonthlySalary.Amount,
                payslip.Allowances
                    .Select(a => new PayComponentDto(a.Name, a.Amount.Amount))
                    .ToList(),
                payslip.TotalAllowances.Amount,
                payslip.GrossSalary.Amount,
                payslip.TaxBreakdown
                    .Select(b => new TaxBracketBreakdownResponse(
                        b.LowerBound.Amount,
                        b.UpperBound?.Amount,
                        b.Rate,
                        b.TaxableAmount.Amount,
                        b.TaxAmount.Amount))
                    .ToList(),
                payslip.IncomeTax.Amount,
                payslip.SocialInsuranceRate,
                payslip.SocialInsuranceCap?.Amount,
                payslip.SocialInsurance.Amount,
                payslip.OtherDeductions
                    .Select(d => new PayComponentDto(d.Name, d.Amount.Amount))
                    .ToList(),
                payslip.TotalOtherDeductions.Amount,
                payslip.NetSalary.Amount,
                payslip.CreatedAtUtc);
        }
        catch (DomainException ex)
        {
            return PayslipErrors.Validation(ex.Message);
        }
    }
}
