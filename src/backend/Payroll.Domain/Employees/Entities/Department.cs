using Payroll.SharedKernel.Common;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Employees.Entities;

public sealed class Department : BaseEntity
{
    public const int NameMaxLength = 200;

    public string Name { get; private set; } = string.Empty;

    private Department()
    {
    }

    private Department(string name)
    {
        Name = name;
    }

    public static Department Create(string name) => new(ValidateName(name));

    public void Rename(string name)
    {
        Name = ValidateName(name);
        MarkUpdated();
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Department name is required.");
        }

        var trimmed = name.Trim();

        if (trimmed.Length > NameMaxLength)
        {
            throw new DomainException($"Department name cannot exceed {NameMaxLength} characters.");
        }

        return trimmed;
    }
}
