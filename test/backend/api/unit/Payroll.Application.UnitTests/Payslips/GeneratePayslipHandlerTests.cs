using Payroll.Application.Payslips;
using Payroll.Application.Payslips.GeneratePayslip;
using Payroll.Application.UnitTests.Employees;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.UnitTests.Payslips;

public class GeneratePayslipHandlerTests
{
    private sealed class FakePayrollRulesProvider : IPayrollRulesProvider
    {
        public PayrollRules GetCurrentRules() =>
            PayrollRules.Create(
                [
                    TaxBracket.Create(0m, 2000m, 0.00m),
                    TaxBracket.Create(2000m, 5000m, 0.10m),
                    TaxBracket.Create(5000m, null, 0.20m)
                ],
                SocialInsuranceRule.Create(0.08m, 400m));
    }

    [Fact]
    public async Task HandleAsync_WithActiveEmployeeAndValidMonth_ReturnsPayslipResponse()
    {
        var store = new InMemoryEmployeeStore();
        var dept = Department.Create("Engineering");
        var title = JobTitle.Create("Senior Developer");
        var employee = Employee.Create(
            "Alice Johnson",
            Email.Create("alice@company.com"),
            title.Id,
            dept.Id,
            new DateOnly(2026, 1, 10),
            Money.FromPositive(5000m),
            EmployeeStatus.Active,
            new DateOnly(2026, 12, 15),
            allowances: [("Housing", Money.FromPositive(1000m))],
            deductions: [("Gym", Money.FromPositive(50m))]);

        store.Departments.Add(dept);
        store.JobTitles.Add(title);
        store.Employees.Add(employee);

        var handler = new GeneratePayslipHandler(
            new InMemoryEmployeeRepository(store),
            new FakePayrollRulesProvider());

        var result = await handler.HandleAsync(new GeneratePayslipQuery(employee.Id, "2026-03"));

        Assert.True(result.IsSuccess);
        Assert.Equal("2026-03", result.Value.Month);
        Assert.Equal(6000m, result.Value.GrossSalary);
        Assert.Equal(500m, result.Value.IncomeTax);
        Assert.Equal(400m, result.Value.SocialInsurance);
        Assert.Equal(50m, result.Value.TotalOtherDeductions);
        Assert.Equal(5050m, result.Value.NetSalary);
    }

    [Fact]
    public async Task HandleAsync_WhenEmployeeNotFound_ReturnsNotFoundError()
    {
        var store = new InMemoryEmployeeStore();
        var handler = new GeneratePayslipHandler(
            new InMemoryEmployeeRepository(store),
            new FakePayrollRulesProvider());

        var result = await handler.HandleAsync(new GeneratePayslipQuery(Guid.NewGuid(), "2026-03"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidMonthFormat_ReturnsValidationError()
    {
        var store = new InMemoryEmployeeStore();
        var employee = Employee.Create(
            "Alice Johnson",
            Email.Create("alice@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 1, 10),
            Money.FromPositive(4000m),
            EmployeeStatus.Active,
            new DateOnly(2026, 12, 15));
        store.Employees.Add(employee);

        var handler = new GeneratePayslipHandler(
            new InMemoryEmployeeRepository(store),
            new FakePayrollRulesProvider());

        var result = await handler.HandleAsync(new GeneratePayslipQuery(employee.Id, "03-2026"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }
}
