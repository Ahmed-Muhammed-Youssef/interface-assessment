using Microsoft.EntityFrameworkCore;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Repositories;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Infrastructure.Employees;

internal sealed class JobTitleRepository(PayrollDbContext dbContext) : IJobTitleRepository
{
    public async Task<JobTitle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.JobTitles.FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<JobTitle?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        var normalized = title.Trim().ToLower();

        var local = dbContext.JobTitles.Local
            .FirstOrDefault(j => j.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase));

        if (local is not null)
        {
            return local;
        }

        return await dbContext.JobTitles
            .FirstOrDefaultAsync(j => j.Title.ToLower() == normalized, cancellationToken);
    }

    public async Task<JobTitle> GetOrCreateAsync(JobTitle jobTitle, CancellationToken cancellationToken = default)
    {
        var existing = await GetByTitleAsync(jobTitle.Title, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        await AddAsync(jobTitle, cancellationToken);
        return jobTitle;
    }

    public async Task<IReadOnlyList<JobTitle>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.JobTitles
            .AsNoTracking()
            .OrderBy(j => j.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(JobTitle jobTitle, CancellationToken cancellationToken = default)
    {
        await dbContext.JobTitles.AddAsync(jobTitle, cancellationToken);
    }
}
