using Payroll.Application.Employees.GetEmployeeById;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.UnitTests.Employees;

public class GetEmployeeByIdHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenEmployeeExists_ReturnsSuccessWithEmployeeResponse()
    {
        var store = new InMemoryEmployeeStore();
        var dept = Department.Create("Finance");
        var title = JobTitle.Create("Accountant");
        var employee = Employee.Create(
            "Alice Brown",
            Email.Create("alice@company.com"),
            title.Id,
            dept.Id,
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(4800m));

        store.Departments.Add(dept);
        store.JobTitles.Add(title);
        store.Employees.Add(employee);

        var handler = new GetEmployeeByIdHandler(new InMemoryEmployeeRepository(store));

        var result = await handler.HandleAsync(new GetEmployeeByIdQuery(employee.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(employee.Id, result.Value.Id);
        Assert.Equal("Alice Brown", result.Value.FullName);
        Assert.Equal("alice@company.com", result.Value.Email);
    }

    [Fact]
    public async Task HandleAsync_WhenEmployeeDoesNotExist_ReturnsNotFoundFailure()
    {
        var store = new InMemoryEmployeeStore();
        var handler = new GetEmployeeByIdHandler(new InMemoryEmployeeRepository(store));

        var result = await handler.HandleAsync(new GetEmployeeByIdQuery(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task HandleAsync_WhenEmployeeIsSoftDeleted_ReturnsNotFoundFailure()
    {
        var store = new InMemoryEmployeeStore();
        var employee = Employee.Create(
            "Deleted User",
            Email.Create("deleted@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(4000m));
        employee.SoftDelete();
        store.Employees.Add(employee);

        var handler = new GetEmployeeByIdHandler(new InMemoryEmployeeRepository(store));

        var result = await handler.HandleAsync(new GetEmployeeByIdQuery(employee.Id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
