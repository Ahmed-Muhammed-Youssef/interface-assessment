using Payroll.SharedKernel.Common;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Employees.Entities;

public sealed class Allowance : BaseEntity
{
    public const int NameMaxLength = 100;

    public Guid EmployeeId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Money Amount { get; private set; } = null!;

    private Allowance()
    {
    }

    private Allowance(Guid employeeId, string name, Money amount)
    {
        EmployeeId = employeeId;
        Name = name;
        Amount = amount;
    }

    public static Allowance Create(Guid employeeId, string name, Money amount)
    {
        if (employeeId == Guid.Empty)
        {
            throw new DomainException("Employee ID is required for an allowance.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Allowance name is required.");
        }

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
        {
            throw new DomainException($"Allowance name cannot exceed {NameMaxLength} characters.");
        }

        if (amount is null || amount.Amount <= 0m)
        {
            throw new DomainException("Allowance amount must be greater than zero.");
        }

        return new Allowance(employeeId, trimmed, amount);
    }
}
