using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees.Entities;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Infrastructure.Employees;

internal sealed class DeductionConfiguration : IEntityTypeConfiguration<Deduction>
{
    public void Configure(EntityTypeBuilder<Deduction> builder)
    {
        builder.ToTable("EmployeeDeductions");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.EmployeeId)
            .IsRequired();

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(Deduction.NameMaxLength);

        builder.Property(d => d.Amount)
            .HasConversion(
                money => money.Amount,
                value => Money.FromPositive(value, "Deduction amount"))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.CreatedAtUtc)
            .IsRequired();

        builder.Property(d => d.UpdatedAtUtc);

        builder.HasIndex(d => new { d.EmployeeId, d.Name })
            .IsUnique();
    }
}
