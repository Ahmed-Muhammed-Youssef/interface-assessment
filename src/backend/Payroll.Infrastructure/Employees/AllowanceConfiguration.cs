using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees.Entities;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Infrastructure.Employees;

internal sealed class AllowanceConfiguration : IEntityTypeConfiguration<Allowance>
{
    public void Configure(EntityTypeBuilder<Allowance> builder)
    {
        builder.ToTable("EmployeeAllowances");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.EmployeeId)
            .IsRequired();

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(Allowance.NameMaxLength);

        builder.Property(a => a.Amount)
            .HasConversion(
                money => money.Amount,
                value => Money.FromPositive(value, "Allowance amount"))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.CreatedAtUtc)
            .IsRequired();

        builder.Property(a => a.UpdatedAtUtc);

        builder.HasIndex(a => new { a.EmployeeId, a.Name })
            .IsUnique();
    }
}
