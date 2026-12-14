using Microsoft.Extensions.DependencyInjection;

namespace Payroll.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services and use-case handlers will be registered here.
        return services;
    }
}
