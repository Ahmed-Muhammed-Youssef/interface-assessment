using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.Domain.Payslips;
using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.UnitTests.Payslips;

public class PayslipTests
{
    private static readonly DateOnly HireDate = new(2026, 2, 15);
    private static readonly DateOnly ReferenceToday = new(2026, 12, 15);

    private static PayrollRules DefaultRules(decimal? insuranceCap = 400m) =>
        PayrollRules.Create(
            [
                TaxBracket.Create(0m, 2000m, 0.00m),
                TaxBracket.Create(2000m, 5000m, 0.10m),
                TaxBracket.Create(5000m, null, 0.20m)
            ],
            SocialInsuranceRule.Create(0.08m, insuranceCap));

    private static Employee CreateEmployee(
        decimal baseSalary,
        EmployeeStatus status = EmployeeStatus.Active,
        IEnumerable<(string Name, Money Amount)>? allowances = null,
        IEnumerable<(string Name, Money Amount)>? deductions = null)
    {
        return Employee.Create(
            "Jane Doe",
            Email.Create("jane.doe@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            HireDate,
            Money.FromPositive(baseSalary),
            status,
            ReferenceToday,
            allowances,
            deductions);
    }

    [Fact]
    public void Generate_WithAllowancesCappedInsuranceAndDeductions_CreatesAggregateWithExactBreakdown()
    {
        var employee = CreateEmployee(
            baseSalary: 6000m,
            allowances: [("Transport", Money.FromPositive(300m)), ("Housing", Money.FromPositive(700m))],
            deductions: [("Health Plan", Money.FromPositive(150m))]);

        var payslip = Payslip.Generate(
            employee,
            PayPeriod.Parse("2026-03"),
            DefaultRules(insuranceCap: 400m));

        Assert.NotEqual(Guid.Empty, payslip.Id);
        Assert.Equal(employee.Id, payslip.EmployeeId);
        Assert.Equal(6000m, payslip.BaseMonthlySalary.Amount);
        Assert.Equal(1000m, payslip.TotalAllowances.Amount);
        Assert.Equal(7000m, payslip.GrossSalary.Amount);
        Assert.Equal(3, payslip.TaxBreakdown.Count);
        Assert.Equal(700m, payslip.IncomeTax.Amount);
        Assert.Equal(400m, payslip.SocialInsurance.Amount);
        Assert.Equal(150m, payslip.TotalOtherDeductions.Amount);
        Assert.Equal(5750m, payslip.NetSalary.Amount);
    }

    [Fact]
    public void Generate_WithZeroAllowancesAndUncappedInsurance_UsesBaseAsGrossAndFullInsuranceRate()
    {
        var employee = CreateEmployee(baseSalary: 6000m);

        var payslip = Payslip.Generate(
            employee,
            PayPeriod.Parse("2026-03"),
            DefaultRules(insuranceCap: null));

        Assert.Empty(payslip.Allowances);
        Assert.Equal(0m, payslip.TotalAllowances.Amount);
        Assert.Equal(6000m, payslip.GrossSalary.Amount);
        Assert.Equal(500m, payslip.IncomeTax.Amount);
        Assert.Equal(480m, payslip.SocialInsurance.Amount);
        Assert.Null(payslip.SocialInsuranceCap);
        Assert.Equal(5020m, payslip.NetSalary.Amount);
    }

    [Theory]
    [InlineData(2000, 0, 1)]
    [InlineData(5000, 300, 2)]
    public void Generate_WhenGrossIsExactlyOnBracketBoundary_DoesNotSpillIntoHigherBracket(
        decimal exactBoundarySalary,
        decimal expectedTax,
        int expectedActiveBracketCount)
    {
        var employee = CreateEmployee(baseSalary: exactBoundarySalary);

        var payslip = Payslip.Generate(
            employee,
            PayPeriod.Parse("2026-03"),
            DefaultRules());

        Assert.Equal(expectedTax, payslip.IncomeTax.Amount);
        Assert.Equal(expectedActiveBracketCount, payslip.TaxBreakdown.Count);
    }

    [Fact]
    public void Generate_WithFractionalCents_AppliesHalfUpAwayFromZeroRoundingPerComponent()
    {
        var rules = PayrollRules.Create(
            [
                TaxBracket.Create(0m, 2000m, 0m),
                TaxBracket.Create(2000m, null, 0.10m)
            ],
            SocialInsuranceRule.Create(0.0333m, null));

        var employee = CreateEmployee(baseSalary: 2000.15m);

        var payslip = Payslip.Generate(employee, PayPeriod.Parse("2026-03"), rules);

        Assert.Equal(0.02m, payslip.IncomeTax.Amount);
        Assert.Equal(66.60m, payslip.SocialInsurance.Amount);
        Assert.Equal(1933.53m, payslip.NetSalary.Amount);
        Assert.Equal(
            payslip.GrossSalary.Amount - payslip.IncomeTax.Amount - payslip.SocialInsurance.Amount - payslip.TotalOtherDeductions.Amount,
            payslip.NetSalary.Amount);
    }

    [Fact]
    public void Generate_WhenEmployeeIsInactive_ThrowsDomainException()
    {
        var inactiveEmployee = CreateEmployee(baseSalary: 4000m, status: EmployeeStatus.Inactive);

        var exception = Assert.Throws<DomainException>(() =>
            Payslip.Generate(inactiveEmployee, PayPeriod.Parse("2026-03"), DefaultRules()));

        Assert.Equal("Cannot generate a payslip for an inactive employee.", exception.Message);
    }

    [Fact]
    public void Generate_WhenEmployeeIsSoftDeleted_ThrowsDomainException()
    {
        var employee = CreateEmployee(baseSalary: 4000m);
        employee.SoftDelete();

        var exception = Assert.Throws<DomainException>(() =>
            Payslip.Generate(employee, PayPeriod.Parse("2026-03"), DefaultRules()));

        Assert.Equal("Cannot generate a payslip for a deleted employee.", exception.Message);
    }

    [Fact]
    public void Generate_WhenPeriodPrecedesHireMonth_ThrowsDomainException()
    {
        var employee = CreateEmployee(baseSalary: 4000m);

        Assert.Throws<DomainException>(() =>
            Payslip.Generate(employee, PayPeriod.Parse("2026-01"), DefaultRules()));
    }

    [Fact]
    public void Generate_WhenPeriodMatchesHireMonth_AppliesFullMonthlySalary()
    {
        var employee = CreateEmployee(baseSalary: 2000m);

        var payslip = Payslip.Generate(employee, PayPeriod.Parse("2026-02"), DefaultRules());

        Assert.Equal(2000m, payslip.GrossSalary.Amount);
        Assert.Equal(1840m, payslip.NetSalary.Amount);
    }

    [Fact]
    public void Generate_WhenOtherDeductionsExceedNetBeforeDeductions_ThrowsDomainException()
    {
        var employee = CreateEmployee(
            baseSalary: 2000m,
            deductions: [("Large Deduction", Money.FromPositive(1900m))]);

        var exception = Assert.Throws<DomainException>(() =>
            Payslip.Generate(employee, PayPeriod.Parse("2026-03"), DefaultRules()));

        Assert.Equal(
            "Other deductions cannot exceed remaining net pay after income tax and social insurance.",
            exception.Message);
    }
}
