using Microsoft.EntityFrameworkCore;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(PayrollDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Employees.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var engineering = Department.Create("Engineering");
        var finance = Department.Create("Finance");
        var humanResources = Department.Create("Human Resources");

        var softwareEngineer = JobTitle.Create("Software Engineer");
        var accountant = JobTitle.Create("Accountant");
        var hrSpecialist = JobTitle.Create("HR Specialist");

        dbContext.Departments.AddRange(engineering, finance, humanResources);
        dbContext.JobTitles.AddRange(softwareEngineer, accountant, hrSpecialist);

        var employees = new[]
        {
            Employee.Create(
                "Sara Hassan",
                Email.Create("sara.hassan@example.com"),
                softwareEngineer.Id,
                engineering.Id,
                new DateOnly(2023, 3, 1),
                Money.FromPositive(6500m),
                allowances: [("Housing", Money.FromPositive(1200m)), ("Transport", Money.FromPositive(300m))],
                deductions: [("Health plan", Money.FromPositive(150m))]),
            Employee.Create(
                "Omar Khalil",
                Email.Create("omar.khalil@example.com"),
                accountant.Id,
                finance.Id,
                new DateOnly(2024, 7, 15),
                Money.FromPositive(4200m),
                allowances: [("Transport", Money.FromPositive(250m))]),
            Employee.Create(
                "Lina Farouk",
                Email.Create("lina.farouk@example.com"),
                hrSpecialist.Id,
                humanResources.Id,
                new DateOnly(2022, 1, 10),
                Money.FromPositive(2000m)),
            Employee.Create(
                "Youssef Nabil",
                Email.Create("youssef.nabil@example.com"),
                softwareEngineer.Id,
                engineering.Id,
                new DateOnly(2021, 9, 5),
                Money.FromPositive(5000m),
                EmployeeStatus.Inactive),
        };

        dbContext.Employees.AddRange(employees);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
