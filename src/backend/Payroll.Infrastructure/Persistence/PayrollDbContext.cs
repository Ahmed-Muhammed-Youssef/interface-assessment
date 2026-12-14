using Microsoft.EntityFrameworkCore;

namespace Payroll.Infrastructure.Persistence;

public class PayrollDbContext(DbContextOptions<PayrollDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PayrollDbContext).Assembly);
    }
}
