using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed class PayrollRules
{
    public IReadOnlyList<TaxBracket> TaxBrackets { get; }
    public SocialInsuranceRule SocialInsurance { get; }

    private PayrollRules(IReadOnlyList<TaxBracket> taxBrackets, SocialInsuranceRule socialInsurance)
    {
        TaxBrackets = taxBrackets;
        SocialInsurance = socialInsurance;
    }

    public static PayrollRules Create(
        IEnumerable<TaxBracket> taxBrackets,
        SocialInsuranceRule socialInsurance)
    {
        if (taxBrackets is null)
        {
            throw new DomainException("Tax brackets configuration is required.");
        }

        if (socialInsurance is null)
        {
            throw new DomainException("Social insurance configuration is required.");
        }

        var ordered = taxBrackets
            .OrderBy(b => b.LowerBound.Amount)
            .ToList();

        if (ordered.Count == 0)
        {
            throw new DomainException("At least one tax bracket must be configured.");
        }

        if (ordered[0].LowerBound.Amount != 0m)
        {
            throw new DomainException("The first tax bracket must start at 0.");
        }

        for (var i = 0; i < ordered.Count - 1; i++)
        {
            var current = ordered[i];
            var next = ordered[i + 1];

            if (current.UpperBound is null)
            {
                throw new DomainException("Only the highest tax bracket may have an unbounded upper limit.");
            }

            if (current.UpperBound != next.LowerBound)
            {
                throw new DomainException(
                    $"Tax brackets must be contiguous without gaps or overlaps (expected next lower bound {current.UpperBound.Amount}, got {next.LowerBound.Amount}).");
            }
        }

        if (ordered[^1].UpperBound is not null)
        {
            throw new DomainException("The highest tax bracket must have no upper bound (null).");
        }

        return new PayrollRules(ordered.AsReadOnly(), socialInsurance);
    }
}
