using System.Net.Mail;
using System.Text.RegularExpressions;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Employees.ValueObjects;

public sealed partial record Email
{
    public const int MaxLength = 254;

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Email is required.");
        }

        var normalized = email.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
        {
            throw new DomainException($"Email cannot exceed {MaxLength} characters.");
        }

        if (!EmailFormatRegex().IsMatch(normalized) || !MailAddress.TryCreate(normalized, out var parsed) || parsed.Address != normalized)
        {
            throw new DomainException("Email format is invalid.");
        }

        return new Email(normalized);
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailFormatRegex();
}
