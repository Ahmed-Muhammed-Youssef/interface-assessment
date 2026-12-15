using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.UnitTests.Payslips.ValueObjects;

public class PayrollRulesTests
{
    [Fact]
    public void Create_WithContiguousBracketsStartingAtZeroAndUnboundedTop_Succeeds()
    {
        var rules = PayrollRules.Create(
            [
                TaxBracket.Create(0m, 2000m, 0m),
                TaxBracket.Create(2000m, 5000m, 0.10m),
                TaxBracket.Create(5000m, null, 0.20m)
            ],
            SocialInsuranceRule.Create(0.08m, 400m));

        Assert.Equal(3, rules.TaxBrackets.Count);
        Assert.Equal(0.08m, rules.SocialInsurance.Rate);
        Assert.Equal(Money.Create(400m), rules.SocialInsurance.Cap);
    }

    [Fact]
    public void Create_WhenFirstBracketDoesNotStartAtZero_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            PayrollRules.Create(
                [TaxBracket.Create(500m, null, 0.10m)],
                SocialInsuranceRule.Create(0.05m)));

        Assert.Equal("The first tax bracket must start at 0.", exception.Message);
    }

    [Fact]
    public void Create_WhenBracketsHaveGap_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            PayrollRules.Create(
                [
                    TaxBracket.Create(0m, 2000m, 0m),
                    TaxBracket.Create(2500m, null, 0.15m)
                ],
                SocialInsuranceRule.Create(0.05m)));
    }

    [Fact]
    public void Create_WhenHighestBracketHasUpperBound_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            PayrollRules.Create(
                [TaxBracket.Create(0m, 5000m, 0.10m)],
                SocialInsuranceRule.Create(0.05m)));

        Assert.Equal("The highest tax bracket must have no upper bound (null).", exception.Message);
    }
}
