using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.UnitTests.Employees;

public class EmployeeTests
{
    private static readonly DateOnly ReferenceToday = new(2026, 12, 14);
    private static readonly Guid DefaultJobTitleId = Guid.NewGuid();
    private static readonly Guid DefaultDepartmentId = Guid.NewGuid();
    private static readonly Email DefaultEmail = Email.Create("john.doe@company.com");
    private static readonly Money DefaultSalary = Money.FromPositive(4500m);

    [Fact]
    public void Create_WithValidInputs_CreatesActiveEmployeeWithTrimmedName()
    {
        var employee = Employee.Create(
            "  John Doe  ",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            currentDate: ReferenceToday);

        Assert.NotEqual(Guid.Empty, employee.Id);
        Assert.Equal("John Doe", employee.FullName);
        Assert.Equal(DefaultEmail, employee.Email);
        Assert.Equal(DefaultJobTitleId, employee.JobTitleId);
        Assert.Equal(DefaultDepartmentId, employee.DepartmentId);
        Assert.Equal(ReferenceToday, employee.HireDate);
        Assert.Equal(DefaultSalary, employee.BaseMonthlySalary);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
        Assert.Null(employee.UpdatedAtUtc);
    }

    [Fact]
    public void Create_WithFullNameAtMaxLength_Succeeds()
    {
        var fullName = new string('A', Employee.FullNameMaxLength);

        var employee = Employee.Create(
            fullName,
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday.AddDays(-10),
            DefaultSalary,
            currentDate: ReferenceToday);

        Assert.Equal(Employee.FullNameMaxLength, employee.FullName.Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceFullName_ThrowsDomainException(string fullName)
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                fullName,
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                ReferenceToday,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Full name is required.", exception.Message);
    }

    [Fact]
    public void Create_WithFullNameExceedingMaxLength_ThrowsDomainException()
    {
        var fullName = new string('A', Employee.FullNameMaxLength + 1);

        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                fullName,
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                ReferenceToday,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal($"Full name cannot exceed {Employee.FullNameMaxLength} characters.", exception.Message);
    }

    [Fact]
    public void Create_WithNullEmail_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                null!,
                DefaultJobTitleId,
                DefaultDepartmentId,
                ReferenceToday,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Email is required.", exception.Message);
    }

    [Fact]
    public void Create_WithEmptyJobTitleId_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                Guid.Empty,
                DefaultDepartmentId,
                ReferenceToday,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Job title is required.", exception.Message);
    }

    [Fact]
    public void Create_WithEmptyDepartmentId_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                DefaultJobTitleId,
                Guid.Empty,
                ReferenceToday,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Department is required.", exception.Message);
    }

    [Fact]
    public void Create_WithDefaultHireDate_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                default,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Hire date is required.", exception.Message);
    }

    [Fact]
    public void Create_WithFutureHireDate_ThrowsDomainException()
    {
        var futureDate = ReferenceToday.AddDays(1);

        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                futureDate,
                DefaultSalary,
                currentDate: ReferenceToday));

        Assert.Equal("Hire date cannot be in the future.", exception.Message);
    }

    [Fact]
    public void Create_WithZeroSalary_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                ReferenceToday,
                Money.Zero,
                currentDate: ReferenceToday));

        Assert.Equal("Base monthly salary must be greater than zero.", exception.Message);
    }

    [Fact]
    public void Create_WithInvalidStatus_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Employee.Create(
                "John Doe",
                DefaultEmail,
                DefaultJobTitleId,
                DefaultDepartmentId,
                ReferenceToday,
                DefaultSalary,
                (EmployeeStatus)999,
                currentDate: ReferenceToday));

        Assert.Equal("Employee status is invalid.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_WithValidInputs_UpdatesPropertiesAndTimestamp()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday.AddMonths(-6),
            DefaultSalary,
            currentDate: ReferenceToday);

        var newEmail = Email.Create("john.updated@company.com");
        var newJobTitleId = Guid.NewGuid();
        var newDepartmentId = Guid.NewGuid();
        var newHireDate = ReferenceToday.AddMonths(-3);

        employee.UpdateDetails(
            "  John M. Doe  ",
            newEmail,
            newJobTitleId,
            newDepartmentId,
            newHireDate,
            ReferenceToday);

        Assert.Equal("John M. Doe", employee.FullName);
        Assert.Equal(newEmail, employee.Email);
        Assert.Equal(newJobTitleId, employee.JobTitleId);
        Assert.Equal(newDepartmentId, employee.DepartmentId);
        Assert.Equal(newHireDate, employee.HireDate);
        Assert.NotNull(employee.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateBaseMonthlySalary_WithValidPositiveSalary_UpdatesSalaryAndTimestamp()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            currentDate: ReferenceToday);

        var newSalary = Money.FromPositive(6200m);

        employee.UpdateBaseMonthlySalary(newSalary);

        Assert.Equal(newSalary, employee.BaseMonthlySalary);
        Assert.NotNull(employee.UpdatedAtUtc);
    }

    [Fact]
    public void Deactivate_WhenActive_TransitionsToInactiveAndSetsTimestamp()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            EmployeeStatus.Active,
            ReferenceToday);

        employee.Deactivate();

        Assert.Equal(EmployeeStatus.Inactive, employee.Status);
        Assert.NotNull(employee.UpdatedAtUtc);
    }

    [Fact]
    public void Activate_WhenInactive_TransitionsToActiveAndSetsTimestamp()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            EmployeeStatus.Inactive,
            ReferenceToday);

        employee.Activate();

        Assert.Equal(EmployeeStatus.Active, employee.Status);
        Assert.NotNull(employee.UpdatedAtUtc);
    }

    [Fact]
    public void SoftDelete_WhenNotDeleted_SetsIsDeletedAndDeletedTimestampWithoutChangingStatus()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            EmployeeStatus.Active,
            ReferenceToday);

        employee.SoftDelete();

        Assert.True(employee.IsDeleted);
        Assert.NotNull(employee.DeletedAtUtc);
        Assert.NotNull(employee.UpdatedAtUtc);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
    }

    [Fact]
    public void ChangeStatus_ToInactiveThenActive_UpdatesStatusAndTimestamp()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            EmployeeStatus.Active,
            ReferenceToday);

        employee.ChangeStatus(EmployeeStatus.Inactive);
        Assert.Equal(EmployeeStatus.Inactive, employee.Status);
        Assert.NotNull(employee.UpdatedAtUtc);

        employee.ChangeStatus(EmployeeStatus.Active);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
    }

    [Fact]
    public void ChangeStatus_WithInvalidStatus_ThrowsDomainException()
    {
        var employee = Employee.Create(
            "John Doe",
            DefaultEmail,
            DefaultJobTitleId,
            DefaultDepartmentId,
            ReferenceToday,
            DefaultSalary,
            EmployeeStatus.Active,
            ReferenceToday);

        var exception = Assert.Throws<DomainException>(() => employee.ChangeStatus((EmployeeStatus)999));

        Assert.Equal("Employee status is invalid.", exception.Message);
    }
}
