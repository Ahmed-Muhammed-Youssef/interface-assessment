using Microsoft.Extensions.DependencyInjection;
using Payroll.Application.Employees.CreateEmployee;
using Payroll.Application.Employees.DeleteEmployee;
using Payroll.Application.Employees.GetEmployeeById;
using Payroll.Application.Employees.ListEmployees;
using Payroll.Application.Employees.UpdateEmployee;
using Payroll.Application.Payslips.GeneratePayslip;

namespace Payroll.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<CreateEmployeeHandler>();
        services.AddScoped<GetEmployeeByIdHandler>();
        services.AddScoped<ListEmployeesHandler>();
        services.AddScoped<UpdateEmployeeHandler>();
        services.AddScoped<DeleteEmployeeHandler>();
        services.AddScoped<GeneratePayslipHandler>();

        return services;
    }
}
