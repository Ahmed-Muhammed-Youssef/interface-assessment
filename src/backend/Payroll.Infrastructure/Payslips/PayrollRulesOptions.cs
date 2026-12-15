using Payroll.Domain.Payslips.ValueObjects;

namespace Payroll.Infrastructure.Payslips;

public sealed class PayrollRulesOptions
{
    public const string SectionName = "PayrollRules";

    public List<TaxBracketOption> TaxBrackets { get; init; } = [];
    public SocialInsuranceOption SocialInsurance { get; init; } = new();

    public PayrollRules ToDomain()
    {
        var brackets = TaxBrackets
            .Select(b => TaxBracket.Create(b.LowerBound, b.UpperBound, b.Rate))
            .ToList();

        var socialInsurance = SocialInsuranceRule.Create(
            SocialInsurance.Rate,
            SocialInsurance.Cap);

        return PayrollRules.Create(brackets, socialInsurance);
    }
}

public sealed class TaxBracketOption
{
    public decimal LowerBound { get; init; }
    public decimal? UpperBound { get; init; }
    public decimal Rate { get; init; }
}

public sealed class SocialInsuranceOption
{
    public decimal Rate { get; set; }
    public decimal? Cap { get; set; }
}
