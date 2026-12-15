using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Payroll.Application.Payslips;
using Payroll.Domain;
using Payroll.Domain.Employees.Repositories;
using Payroll.Infrastructure.Employees;
using Payroll.Infrastructure.Payslips;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<PayrollDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null));
            }
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PayrollDbContext>());
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IJobTitleRepository, JobTitleRepository>();

        services.AddSingleton<IConfigureOptions<PayrollRulesOptions>, PayrollRulesOptionsSetup>();
        services.AddSingleton<IValidateOptions<PayrollRulesOptions>, PayrollRulesOptionsValidator>();
        services.AddOptions<PayrollRulesOptions>().ValidateOnStart();
        services.AddSingleton<IPayrollRulesProvider, ConfigurationPayrollRulesProvider>();

        return services;
    }
}
