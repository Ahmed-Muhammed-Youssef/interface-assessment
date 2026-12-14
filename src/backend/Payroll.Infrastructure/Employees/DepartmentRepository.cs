using Microsoft.EntityFrameworkCore;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Repositories;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Infrastructure.Employees;

internal sealed class DepartmentRepository(PayrollDbContext dbContext) : IDepartmentRepository
{
    public async Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Departments.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();

        var local = dbContext.Departments.Local
            .FirstOrDefault(d => d.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (local is not null)
        {
            return local;
        }

        return await dbContext.Departments
            .FirstOrDefaultAsync(d => d.Name.ToLower() == normalized, cancellationToken);
    }

    public async Task<Department> GetOrCreateAsync(Department department, CancellationToken cancellationToken = default)
    {
        var existing = await GetByNameAsync(department.Name, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        await AddAsync(department, cancellationToken);
        return department;
    }

    public async Task<IReadOnlyList<Department>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Department department, CancellationToken cancellationToken = default)
    {
        await dbContext.Departments.AddAsync(department, cancellationToken);
    }
}
