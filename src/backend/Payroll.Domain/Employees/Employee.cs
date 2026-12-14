using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Common;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.Employees;

public sealed class Employee : AggregateRoot, ISoftDeletable
{
    public const int FullNameMaxLength = 100;

    public string FullName { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public Guid JobTitleId { get; private set; }
    public JobTitle? JobTitle { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Department? Department { get; private set; }
    public DateOnly HireDate { get; private set; }
    public Money BaseMonthlySalary { get; private set; } = null!;
    public EmployeeStatus Status { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    private Employee()
    {
    }

    private Employee(
        string fullName,
        Email email,
        Guid jobTitleId,
        Guid departmentId,
        DateOnly hireDate,
        Money baseMonthlySalary,
        EmployeeStatus status)
    {
        FullName = fullName;
        Email = email;
        JobTitleId = jobTitleId;
        DepartmentId = departmentId;
        HireDate = hireDate;
        BaseMonthlySalary = baseMonthlySalary;
        Status = status;
    }

    public static Employee Create(
        string fullName,
        Email email,
        Guid jobTitleId,
        Guid departmentId,
        DateOnly hireDate,
        Money baseMonthlySalary,
        EmployeeStatus status = EmployeeStatus.Active,
        DateOnly? currentDate = null)
    {
        return new Employee(
            ValidateFullName(fullName),
            ValidateEmail(email),
            ValidateRequiredId(jobTitleId, "Job title"),
            ValidateRequiredId(departmentId, "Department"),
            ValidateHireDate(hireDate, currentDate),
            ValidateSalary(baseMonthlySalary),
            ValidateStatus(status));
    }

    public void UpdateDetails(
        string fullName,
        Email email,
        Guid jobTitleId,
        Guid departmentId,
        DateOnly hireDate,
        DateOnly? currentDate = null)
    {
        FullName = ValidateFullName(fullName);
        Email = ValidateEmail(email);
        JobTitleId = ValidateRequiredId(jobTitleId, "Job title");
        DepartmentId = ValidateRequiredId(departmentId, "Department");
        HireDate = ValidateHireDate(hireDate, currentDate);
        MarkUpdated();
    }

    public void UpdateBaseMonthlySalary(Money baseMonthlySalary)
    {
        BaseMonthlySalary = ValidateSalary(baseMonthlySalary);
        MarkUpdated();
    }

    public void Activate()
    {
        if (Status == EmployeeStatus.Active)
        {
            return;
        }

        Status = EmployeeStatus.Active;
        MarkUpdated();
    }

    public void Deactivate()
    {
        if (Status == EmployeeStatus.Inactive)
        {
            return;
        }

        Status = EmployeeStatus.Inactive;
        MarkUpdated();
    }

    public void ChangeStatus(EmployeeStatus status)
    {
        switch (ValidateStatus(status))
        {
            case EmployeeStatus.Active:
                Activate();
                break;
            case EmployeeStatus.Inactive:
                Deactivate();
                break;
        }
    }

    public void SoftDelete()
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    private static string ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("Full name is required.");
        }

        var trimmed = fullName.Trim();

        if (trimmed.Length > FullNameMaxLength)
        {
            throw new DomainException($"Full name cannot exceed {FullNameMaxLength} characters.");
        }

        return trimmed;
    }

    private static Email ValidateEmail(Email email)
    {
        return email ?? throw new DomainException("Email is required.");
    }

    private static Guid ValidateRequiredId(Guid id, string entityName)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException($"{entityName} is required.");
        }

        return id;
    }

    private static DateOnly ValidateHireDate(DateOnly hireDate, DateOnly? currentDate)
    {
        if (hireDate == default)
        {
            throw new DomainException("Hire date is required.");
        }

        var today = currentDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        if (hireDate > today)
        {
            throw new DomainException("Hire date cannot be in the future.");
        }

        return hireDate;
    }

    private static Money ValidateSalary(Money salary)
    {
        if (salary is null)
        {
            throw new DomainException("Base monthly salary is required.");
        }

        if (salary.Amount <= 0m)
        {
            throw new DomainException("Base monthly salary must be greater than zero.");
        }

        return salary;
    }

    private static EmployeeStatus ValidateStatus(EmployeeStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new DomainException("Employee status is invalid.");
        }

        return status;
    }
}
