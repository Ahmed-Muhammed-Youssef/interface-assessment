using Microsoft.EntityFrameworkCore;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.Repositories;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Infrastructure.Employees;

internal sealed class EmployeeRepository(PayrollDbContext dbContext) : IEmployeeRepository
{
    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Employees
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Allowances)
            .Include(e => e.Deductions)
            .AsSplitQuery()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await dbContext.Employees
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Allowances)
            .Include(e => e.Deductions)
            .AsSplitQuery()
            .FirstOrDefaultAsync(e => e.Email.Value == email.Value, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        Email email,
        Guid? excludeEmployeeId = null,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Employees
            .AnyAsync(
                e => e.Email.Value == email.Value && (!excludeEmployeeId.HasValue || e.Id != excludeEmployeeId.Value),
                cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Allowances)
            .Include(e => e.Deductions)
            .AsSplitQuery()
            .OrderByDescending(e => e.CreatedAtUtc)
            .ThenBy(e => e.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search = null,
        EmployeeStatus? status = null,
        string? department = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Allowances)
            .Include(e => e.Deductions)
            .AsSplitQuery()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e =>
                e.FullName.Contains(term) ||
                e.Email.Value.Contains(term) ||
                e.Department!.Name.Contains(term) ||
                e.JobTitle!.Title.Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var departmentNormalized = department.Trim().ToLower();
            query = query.Where(e => e.Department!.Name.ToLower() == departmentNormalized);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(e => e.CreatedAtUtc)
            .ThenBy(e => e.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await dbContext.Employees.AddAsync(employee, cancellationToken);
    }

    public void Update(Employee employee)
    {
        if (dbContext.Entry(employee).State == EntityState.Detached)
        {
            dbContext.Employees.Update(employee);
        }
    }
}
