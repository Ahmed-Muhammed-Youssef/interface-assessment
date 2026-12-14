using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Api.IntegrationTests.Employees;

public sealed class PayrollApiWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _databaseName = $"PayrollDb_IntegrationTests_{Guid.NewGuid():N}";

    public string ConnectionString =>
        $"Server=localhost,1433;Database={_databaseName};User Id=sa;Password=PayrollDev_2026!;TrustServerCertificate=True;Encrypt=False";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<PayrollDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<PayrollDbContext>>();
            services.AddDbContext<PayrollDbContext>(options =>
                options.UseSqlServer(ConnectionString));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
        await dbContext.Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }
}
