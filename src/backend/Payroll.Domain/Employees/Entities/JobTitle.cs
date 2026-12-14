using Payroll.SharedKernel.Common;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Employees.Entities;

public sealed class JobTitle : BaseEntity
{
    public const int TitleMaxLength = 200;

    public string Title { get; private set; } = string.Empty;

    private JobTitle()
    {
    }

    private JobTitle(string title)
    {
        Title = title;
    }

    public static JobTitle Create(string title) => new(ValidateTitle(title));

    public void Rename(string title)
    {
        Title = ValidateTitle(title);
        MarkUpdated();
    }

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Job title is required.");
        }

        var trimmed = title.Trim();

        if (trimmed.Length > TitleMaxLength)
        {
            throw new DomainException($"Job title cannot exceed {TitleMaxLength} characters.");
        }

        return trimmed;
    }
}
