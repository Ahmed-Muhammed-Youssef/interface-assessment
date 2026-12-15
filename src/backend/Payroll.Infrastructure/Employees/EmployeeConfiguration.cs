using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Infrastructure.Employees;

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(Employee.FullNameMaxLength);

        builder.OwnsOne(e => e.Email, emailBuilder =>
        {
            emailBuilder.Property(p => p.Value)
                .HasColumnName("Email")
                .IsRequired()
                .HasMaxLength(Email.MaxLength);

            emailBuilder.HasIndex(p => p.Value)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        });

        builder.Navigation(e => e.Email).IsRequired();

        builder.Property(e => e.BaseMonthlySalary)
            .HasConversion(
                money => money.Amount,
                value => Money.FromPositive(value, "Base monthly salary"))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.HireDate)
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.IsDeleted)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(e => e.DeletedAtUtc);

        builder.Property(e => e.CreatedAtUtc)
            .IsRequired();

        builder.Property(e => e.UpdatedAtUtc);

        builder.HasOne(e => e.Department)
            .WithMany()
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.JobTitle)
            .WithMany()
            .HasForeignKey(e => e.JobTitleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Allowances)
            .WithOne()
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.Allowances)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(e => e.Deductions)
            .WithOne()
            .HasForeignKey(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.Deductions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
