using Payroll.Domain.Employees.Entities;

namespace Payroll.Domain.Employees.Repositories;

public interface IJobTitleRepository
{
    Task<JobTitle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<JobTitle?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
    Task<JobTitle> GetOrCreateAsync(JobTitle jobTitle, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobTitle>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(JobTitle jobTitle, CancellationToken cancellationToken = default);
}
