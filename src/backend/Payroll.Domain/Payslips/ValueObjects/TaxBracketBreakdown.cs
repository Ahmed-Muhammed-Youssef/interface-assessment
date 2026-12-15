using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed record TaxBracketBreakdown(
    Money LowerBound,
    Money? UpperBound,
    decimal Rate,
    Money TaxableAmount,
    Money TaxAmount);
