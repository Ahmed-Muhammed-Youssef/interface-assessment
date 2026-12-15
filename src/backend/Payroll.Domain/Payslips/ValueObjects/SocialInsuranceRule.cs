using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed record SocialInsuranceRule
{
    public decimal Rate { get; }
    public Money? Cap { get; }

    private SocialInsuranceRule(decimal rate, Money? cap)
    {
        Rate = rate;
        Cap = cap;
    }

    public static SocialInsuranceRule Create(decimal rate, decimal? cap = null)
    {
        if (rate is < 0m or > 1m)
        {
            throw new DomainException("Social insurance rate must be between 0 and 1.");
        }

        Money? capMoney = null;
        if (cap.HasValue)
        {
            capMoney = Money.FromPositive(cap.Value, "Social insurance cap");
        }

        return new SocialInsuranceRule(rate, capMoney);
    }

    public Money Calculate(Money baseMonthlySalary)
    {
        ArgumentNullException.ThrowIfNull(baseMonthlySalary);

        var uncapped = Money.Create(baseMonthlySalary.Amount * Rate);
        return Cap is not null && uncapped > Cap ? Cap : uncapped;
    }
}
