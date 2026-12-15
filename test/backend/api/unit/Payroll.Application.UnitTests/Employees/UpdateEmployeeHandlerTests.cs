using Payroll.Application.Employees.UpdateEmployee;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.UnitTests.Employees;

public class UpdateEmployeeHandlerTests
{
    private static readonly DateOnly PastDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-20));

    private static UpdateEmployeeHandler CreateHandler(InMemoryEmployeeStore store) =>
        new(
            new InMemoryEmployeeRepository(store),
            new InMemoryDepartmentRepository(store),
            new InMemoryJobTitleRepository(store),
            new FakeUnitOfWork(store));

    [Fact]
    public async Task HandleAsync_WithValidUpdateAndStatusChanges_ReturnsSuccessAndPersistsChanges()
    {
        var store = new InMemoryEmployeeStore();
        var oldDept = Department.Create("Operations");
        var oldTitle = JobTitle.Create("Coordinator");
        var employee = Employee.Create(
            "Sam Lee",
            Email.Create("sam@company.com"),
            oldTitle.Id,
            oldDept.Id,
            PastDate,
            Money.FromPositive(3500m));

        store.Departments.Add(oldDept);
        store.JobTitles.Add(oldTitle);
        store.Employees.Add(employee);

        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new UpdateEmployeeCommand(
            employee.Id,
            "Samuel Lee",
            "sam@company.com",
            "Operations Lead",
            "Logistics",
            PastDate.AddDays(1),
            6100m,
            EmployeeStatus.Inactive));

        Assert.True(result.IsSuccess);
        Assert.Equal("Samuel Lee", result.Value.FullName);
        Assert.Equal("Operations Lead", result.Value.JobTitle);
        Assert.Equal("Logistics", result.Value.Department);
        Assert.Equal(6100m, result.Value.BaseMonthlySalary);
        Assert.Equal(EmployeeStatus.Inactive, result.Value.Status);
        Assert.Equal(2, store.Departments.Count);
        Assert.Equal(2, store.JobTitles.Count);
        Assert.Equal(1, store.SaveChangesCount);

        var reactivated = await handler.HandleAsync(new UpdateEmployeeCommand(
            employee.Id,
            "Samuel Lee",
            "sam@company.com",
            "Operations Lead",
            "Logistics",
            PastDate.AddDays(1),
            6100m,
            EmployeeStatus.Active));

        Assert.True(reactivated.IsSuccess);
        Assert.Equal(EmployeeStatus.Active, reactivated.Value.Status);
    }

    [Fact]
    public async Task HandleAsync_WhenEmailBelongsToAnotherEmployee_ReturnsConflictFailure()
    {
        var store = new InMemoryEmployeeStore();
        var first = Employee.Create(
            "First",
            Email.Create("first@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            PastDate,
            Money.FromPositive(4000m));
        var second = Employee.Create(
            "Second",
            Email.Create("second@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            PastDate,
            Money.FromPositive(4000m));

        store.Employees.AddRange([first, second]);

        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new UpdateEmployeeCommand(
            second.Id,
            "Second",
            "first@company.com",
            "Dev",
            "IT",
            PastDate,
            4500m));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task HandleAsync_WhenEmployeeDoesNotExist_ReturnsNotFoundFailure()
    {
        var store = new InMemoryEmployeeStore();
        var handler = CreateHandler(store);

        var result = await handler.HandleAsync(new UpdateEmployeeCommand(
            Guid.NewGuid(),
            "Nobody",
            "nobody@company.com",
            "Dev",
            "IT",
            PastDate,
            4000m));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
