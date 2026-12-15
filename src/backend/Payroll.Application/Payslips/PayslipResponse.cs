using Payroll.Application.Employees;

namespace Payroll.Application.Payslips;

public sealed record TaxBracketBreakdownResponse(
    decimal LowerBound,
    decimal? UpperBound,
    decimal Rate,
    decimal TaxableAmount,
    decimal TaxAmount);

public sealed record PayslipResponse(
    Guid Id,
    Guid EmployeeId,
    string FullName,
    string Email,
    string Department,
    string JobTitle,
    string Month,
    decimal BaseMonthlySalary,
    IReadOnlyList<PayComponentDto> Allowances,
    decimal TotalAllowances,
    decimal GrossSalary,
    IReadOnlyList<TaxBracketBreakdownResponse> TaxBreakdown,
    decimal IncomeTax,
    decimal SocialInsuranceRate,
    decimal? SocialInsuranceCap,
    decimal SocialInsurance,
    IReadOnlyList<PayComponentDto> OtherDeductions,
    decimal TotalOtherDeductions,
    decimal NetSalary,
    DateTime GeneratedAtUtc);
