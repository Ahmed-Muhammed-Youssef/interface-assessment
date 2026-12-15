using Payroll.Application.Employees.ListEmployees;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.UnitTests.Employees;

public class ListEmployeesHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithInvalidPageArguments_ClampsToValidDefaults()
    {
        var store = new InMemoryEmployeeStore();
        var dept = Department.Create("Engineering");
        var title = JobTitle.Create("Engineer");
        store.Departments.Add(dept);
        store.JobTitles.Add(title);

        for (var i = 1; i <= 3; i++)
        {
            store.Employees.Add(Employee.Create(
                $"Employee {i}",
                Email.Create($"emp{i}@company.com"),
                title.Id,
                dept.Id,
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-i)),
                Money.FromPositive(3000m + i)));
        }

        var handler = new ListEmployeesHandler(new InMemoryEmployeeRepository(store));

        var result = await handler.HandleAsync(new ListEmployeesQuery(Page: -2, PageSize: 500));

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Page);
        Assert.Equal(ListEmployeesHandler.MaxPageSize, result.Value.PageSize);
        Assert.Equal(3, result.Value.TotalCount);
        Assert.Equal(1, result.Value.TotalPages);
        Assert.Equal(3, result.Value.Items.Count);
    }

    [Fact]
    public async Task HandleAsync_WithStatusAndDepartmentFilters_ReturnsMatchingPageOnly()
    {
        var store = new InMemoryEmployeeStore();
        var eng = Department.Create("Engineering");
        var hr = Department.Create("HR");
        var title = JobTitle.Create("Specialist");
        store.Departments.AddRange([eng, hr]);
        store.JobTitles.Add(title);

        var activeEng = Employee.Create(
            "Active Eng",
            Email.Create("active.eng@company.com"),
            title.Id,
            eng.Id,
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(5000m),
            EmployeeStatus.Active);

        var inactiveEng = Employee.Create(
            "Inactive Eng",
            Email.Create("inactive.eng@company.com"),
            title.Id,
            eng.Id,
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(5000m),
            EmployeeStatus.Inactive);

        var activeHr = Employee.Create(
            "Active HR",
            Email.Create("active.hr@company.com"),
            title.Id,
            hr.Id,
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
            Money.FromPositive(4500m),
            EmployeeStatus.Active);

        store.Employees.AddRange([activeEng, inactiveEng, activeHr]);

        var handler = new ListEmployeesHandler(new InMemoryEmployeeRepository(store));

        var result = await handler.HandleAsync(new ListEmployeesQuery(
            Page: 1,
            PageSize: 10,
            Status: EmployeeStatus.Active,
            Department: "engineering"));

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Items);
        Assert.Equal(activeEng.Id, result.Value.Items[0].Id);
        Assert.Equal(1, result.Value.TotalCount);
    }
}
