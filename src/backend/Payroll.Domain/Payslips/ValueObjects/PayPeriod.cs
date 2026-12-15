using System.Globalization;
using System.Text.RegularExpressions;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed partial record PayPeriod : IComparable<PayPeriod>
{
    public int Year { get; }
    public int Month { get; }

    private PayPeriod(int year, int month)
    {
        Year = year;
        Month = month;
    }

    public static PayPeriod Create(int year, int month)
    {
        if (year is < 1900 or > 2100)
        {
            throw new DomainException("Pay period year must be between 1900 and 2100.");
        }

        if (month is < 1 or > 12)
        {
            throw new DomainException("Pay period month must be between 1 and 12.");
        }

        return new PayPeriod(year, month);
    }

    public static PayPeriod Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Pay period month is required in YYYY-MM format.");
        }

        var trimmed = value.Trim();
        var match = YearMonthRegex().Match(trimmed);
        if (!match.Success)
        {
            throw new DomainException("Pay period month must match YYYY-MM format (e.g. 2026-03).");
        }

        var year = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var month = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);

        return Create(year, month);
    }

    public static PayPeriod FromDate(DateOnly date) => Create(date.Year, date.Month);

    public int CompareTo(PayPeriod? other)
    {
        if (other is null)
        {
            return 1;
        }

        var yearComparison = Year.CompareTo(other.Year);
        return yearComparison != 0 ? yearComparison : Month.CompareTo(other.Month);
    }

    public static bool operator <(PayPeriod left, PayPeriod right) => left.CompareTo(right) < 0;
    public static bool operator >(PayPeriod left, PayPeriod right) => left.CompareTo(right) > 0;
    public static bool operator <=(PayPeriod left, PayPeriod right) => left.CompareTo(right) <= 0;
    public static bool operator >=(PayPeriod left, PayPeriod right) => left.CompareTo(right) >= 0;

    public override string ToString() => $"{Year:D4}-{Month:D2}";

    [GeneratedRegex(@"^(\d{4})-(\d{2})$", RegexOptions.CultureInvariant)]
    private static partial Regex YearMonthRegex();
}
