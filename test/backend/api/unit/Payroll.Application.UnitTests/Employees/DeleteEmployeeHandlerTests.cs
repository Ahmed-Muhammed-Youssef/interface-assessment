using Payroll.Application.Employees.DeleteEmployee;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.UnitTests.Employees;

public class DeleteEmployeeHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenEmployeeExists_SoftDeletesWithoutChangingStatus()
    {
        var store = new InMemoryEmployeeStore();
        var employee = Employee.Create(
            "John Doe",
            Email.Create("john@company.com"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(4500m),
            EmployeeStatus.Active);
        store.Employees.Add(employee);

        var handler = new DeleteEmployeeHandler(
            new InMemoryEmployeeRepository(store),
            new FakeUnitOfWork(store));

        var result = await handler.HandleAsync(new DeleteEmployeeCommand(employee.Id));

        Assert.True(result.IsSuccess);
        Assert.True(employee.IsDeleted);
        Assert.NotNull(employee.DeletedAtUtc);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
        Assert.Equal(1, store.SaveChangesCount);
    }

    [Fact]
    public async Task HandleAsync_WhenEmployeeDoesNotExist_ReturnsNotFoundFailure()
    {
        var store = new InMemoryEmployeeStore();
        var handler = new DeleteEmployeeHandler(
            new InMemoryEmployeeRepository(store),
            new FakeUnitOfWork(store));

        var result = await handler.HandleAsync(new DeleteEmployeeCommand(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
