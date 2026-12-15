using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.UnitTests.Employees.Entities;

public class AllowanceAndDeductionTests
{
    private static readonly DateOnly ReferenceToday = new(2026, 12, 14);

    private static Employee CreateSampleEmployee() =>
        Employee.Create(
            "Jane Doe",
            Email.Create("jane@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            ReferenceToday,
            Money.FromPositive(5000m),
            currentDate: ReferenceToday);

    [Fact]
    public void AllowanceCreate_WithValidInputs_TrimsNameAndSetsAmount()
    {
        var employeeId = Guid.NewGuid();
        var allowance = Allowance.Create(employeeId, "  Housing  ", Money.FromPositive(800m));

        Assert.Equal(employeeId, allowance.EmployeeId);
        Assert.Equal("Housing", allowance.Name);
        Assert.Equal(800m, allowance.Amount.Amount);
    }

    [Fact]
    public void DeductionCreate_WithZeroAmount_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(
            () => Deduction.Create(Guid.NewGuid(), "Loan", Money.Zero));

        Assert.Equal("Deduction amount must be greater than zero.", exception.Message);
    }

    [Fact]
    public void SetAllowances_WithDuplicateCaseInsensitiveNames_ThrowsDomainException()
    {
        var employee = CreateSampleEmployee();

        var exception = Assert.Throws<DomainException>(() =>
            employee.SetAllowances([
                ("Housing", Money.FromPositive(500m)),
                (" housing ", Money.FromPositive(300m))
            ]));

        Assert.Equal("Duplicate allowance 'housing' is not allowed.", exception.Message);
    }

    [Fact]
    public void SetDeductions_WithDuplicateCaseInsensitiveNames_ThrowsDomainException()
    {
        var employee = CreateSampleEmployee();

        var exception = Assert.Throws<DomainException>(() =>
            employee.SetDeductions([
                ("Loan", Money.FromPositive(100m)),
                ("LOAN", Money.FromPositive(200m))
            ]));

        Assert.Equal("Duplicate deduction 'LOAN' is not allowed.", exception.Message);
    }
}
