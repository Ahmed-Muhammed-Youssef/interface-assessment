using Payroll.SharedKernel.Exceptions;

namespace Payroll.SharedKernel.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Zero => new(0m);

    public static Money Create(decimal amount)
    {
        if (amount < 0m)
        {
            throw new DomainException("Amount cannot be negative.");
        }

        return new Money(decimal.Round(amount, 2, MidpointRounding.AwayFromZero));
    }

    public static Money FromPositive(decimal amount, string fieldName = "Amount")
    {
        if (amount <= 0m)
        {
            throw new DomainException($"{fieldName} must be greater than zero.");
        }

        return new Money(decimal.Round(amount, 2, MidpointRounding.AwayFromZero));
    }

    public static Money Sum(IEnumerable<Money> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var total = 0m;
        foreach (var value in values)
        {
            total += value.Amount;
        }

        return Create(total);
    }

    public static Money operator +(Money left, Money right) => Create(left.Amount + right.Amount);

    public static Money operator -(Money left, Money right) => Create(left.Amount - right.Amount);

    public static Money operator *(Money left, decimal multiplier) => Create(left.Amount * multiplier);

    public static bool operator >(Money left, Money right) => left.Amount > right.Amount;

    public static bool operator <(Money left, Money right) => left.Amount < right.Amount;

    public static bool operator >=(Money left, Money right) => left.Amount >= right.Amount;

    public static bool operator <=(Money left, Money right) => left.Amount <= right.Amount;

    public override string ToString() => Amount.ToString("F2");
}
