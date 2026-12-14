using Payroll.Application.Employees.CreateEmployee;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Results;

namespace Payroll.Application.UnitTests.Employees;

public class CreateEmployeeHandlerTests
{
    private static readonly DateOnly PastHireDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10));

    private static CreateEmployeeHandler CreateHandler(InMemoryEmployeeStore store) =>
        new(
            new InMemoryEmployeeRepository(store),
            new InMemoryDepartmentRepository(store),
            new InMemoryJobTitleRepository(store),
            new FakeUnitOfWork(store));

    [Fact]
    public async Task HandleAsync_WithNewDepartmentAndJobTitle_ReturnsSuccessAndCreatesNormalizedEntities()
    {
        var store = new InMemoryEmployeeStore();
        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new CreateEmployeeCommand(
            "Jane Doe",
            "Jane.Doe@Company.com",
            "Senior Engineer",
            "Engineering",
            PastHireDate,
            7500m));

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal("Jane Doe", result.Value.FullName);
        Assert.Equal("jane.doe@company.com", result.Value.Email);
        Assert.Equal("Senior Engineer", result.Value.JobTitle);
        Assert.Equal("Engineering", result.Value.Department);
        Assert.Equal(7500m, result.Value.BaseMonthlySalary);
        Assert.Equal(EmployeeStatus.Active, result.Value.Status);
        Assert.Single(store.Employees);
        Assert.Single(store.Departments);
        Assert.Single(store.JobTitles);
        Assert.Equal(1, store.SaveChangesCount);
    }

    [Fact]
    public async Task HandleAsync_WithExistingDepartmentAndJobTitleDifferentCase_ReusesExistingRows()
    {
        var store = new InMemoryEmployeeStore();
        store.Departments.Add(Department.Create("Engineering"));
        store.JobTitles.Add(JobTitle.Create("Backend Developer"));
        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new CreateEmployeeCommand(
            "Bob Smith",
            "bob@company.com",
            "  backend developer ",
            " engineering ",
            PastHireDate,
            5000m));

        Assert.True(result.IsSuccess);
        Assert.Equal("Engineering", result.Value.Department);
        Assert.Equal("Backend Developer", result.Value.JobTitle);
        Assert.Single(store.Departments);
        Assert.Single(store.JobTitles);
    }

    [Fact]
    public async Task HandleAsync_WithDuplicateEmail_ReturnsConflictFailure()
    {
        var store = new InMemoryEmployeeStore();
        var dept = Department.Create("HR");
        var title = JobTitle.Create("Specialist");
        store.Departments.Add(dept);
        store.JobTitles.Add(title);
        store.Employees.Add(Employee.Create(
            "Existing User",
            Email.Create("dup@company.com"),
            title.Id,
            dept.Id,
            PastHireDate,
            Money.FromPositive(4000m)));

        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new CreateEmployeeCommand(
            "New User",
            "DUP@company.com",
            "Specialist",
            "HR",
            PastHireDate,
            4200m));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task HandleAsync_WithFutureHireDate_ReturnsValidationFailure()
    {
        var store = new InMemoryEmployeeStore();
        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new CreateEmployeeCommand(
            "Future User",
            "future@company.com",
            "Analyst",
            "Finance",
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
            4000m));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }
}
