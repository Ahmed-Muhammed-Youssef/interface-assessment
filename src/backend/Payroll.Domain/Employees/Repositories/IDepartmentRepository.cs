using Payroll.Domain.Employees.Entities;

namespace Payroll.Domain.Employees.Repositories;

public interface IDepartmentRepository
{
    Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<Department> GetOrCreateAsync(Department department, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Department>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Department department, CancellationToken cancellationToken = default);
}
