using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed record TaxBracket
{
    public Money LowerBound { get; }
    public Money? UpperBound { get; }
    public decimal Rate { get; }

    private TaxBracket(Money lowerBound, Money? upperBound, decimal rate)
    {
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Rate = rate;
    }

    public static TaxBracket Create(decimal lowerBound, decimal? upperBound, decimal rate)
    {
        if (lowerBound < 0m)
        {
            throw new DomainException("Tax bracket lower bound cannot be negative.");
        }

        if (rate is < 0m or > 1m)
        {
            throw new DomainException("Tax bracket rate must be between 0 and 1.");
        }

        var lower = Money.Create(lowerBound);
        Money? upper = null;

        if (upperBound.HasValue)
        {
            if (upperBound.Value <= lower.Amount)
            {
                throw new DomainException("Tax bracket upper bound must be greater than its lower bound.");
            }

            upper = Money.Create(upperBound.Value);
        }

        return new TaxBracket(lower, upper, rate);
    }
}
