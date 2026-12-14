using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees.Entities;

namespace Payroll.Infrastructure.Employees;

internal sealed class JobTitleConfiguration : IEntityTypeConfiguration<JobTitle>
{
    public void Configure(EntityTypeBuilder<JobTitle> builder)
    {
        builder.ToTable("JobTitles");

        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).ValueGeneratedNever();

        builder.Property(j => j.Title)
            .IsRequired()
            .HasMaxLength(JobTitle.TitleMaxLength);

        builder.HasIndex(j => j.Title)
            .IsUnique();

        builder.Property(j => j.CreatedAtUtc)
            .IsRequired();

        builder.Property(j => j.UpdatedAtUtc);
    }
}
