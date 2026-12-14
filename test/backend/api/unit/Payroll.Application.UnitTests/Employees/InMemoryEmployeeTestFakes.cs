using Payroll.Domain;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Employees.Repositories;
using Payroll.Domain.Employees.ValueObjects;

namespace Payroll.Application.UnitTests.Employees;

internal sealed class InMemoryEmployeeStore
{
    public List<Employee> Employees { get; } = [];
    public List<Department> Departments { get; } = [];
    public List<JobTitle> JobTitles { get; } = [];
    public int SaveChangesCount { get; set; }
}

internal sealed class FixedTimeProvider(DateTimeOffset fixedUtcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => fixedUtcNow;
}

internal sealed class FakeUnitOfWork(InMemoryEmployeeStore store) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        store.SaveChangesCount++;
        return Task.FromResult(1);
    }
}

internal sealed class InMemoryDepartmentRepository(InMemoryEmployeeStore store) : IDepartmentRepository
{
    public Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.Departments.FirstOrDefault(d => d.Id == id));

    public Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.Departments.FirstOrDefault(
            d => d.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)));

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

    public Task<IReadOnlyList<Department>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Department>>(store.Departments.ToList());

    public Task AddAsync(Department department, CancellationToken cancellationToken = default)
    {
        store.Departments.Add(department);
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryJobTitleRepository(InMemoryEmployeeStore store) : IJobTitleRepository
{
    public Task<JobTitle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.JobTitles.FirstOrDefault(j => j.Id == id));

    public Task<JobTitle?> GetByTitleAsync(string title, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.JobTitles.FirstOrDefault(
            j => j.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase)));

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

    public Task<IReadOnlyList<JobTitle>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<JobTitle>>(store.JobTitles.ToList());

    public Task AddAsync(JobTitle jobTitle, CancellationToken cancellationToken = default)
    {
        store.JobTitles.Add(jobTitle);
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryEmployeeRepository(InMemoryEmployeeStore store) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.Employees.FirstOrDefault(e => !e.IsDeleted && e.Id == id));

    public Task<Employee?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(store.Employees.FirstOrDefault(e => !e.IsDeleted && e.Email == email));

    public Task<bool> ExistsByEmailAsync(
        Email email,
        Guid? excludeEmployeeId = null,
        CancellationToken cancellationToken = default)
    {
        var exists = store.Employees.Any(e =>
            !e.IsDeleted &&
            e.Email == email &&
            (!excludeEmployeeId.HasValue || e.Id != excludeEmployeeId.Value));

        return Task.FromResult(exists);
    }

    public Task<IReadOnlyList<Employee>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Employee>>(store.Employees.Where(e => !e.IsDeleted).ToList());

    public Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search = null,
        EmployeeStatus? status = null,
        string? department = null,
        CancellationToken cancellationToken = default)
    {
        var query = store.Employees.Where(e => !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e =>
                e.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                e.Email.Value.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var dept = store.Departments.FirstOrDefault(
                d => d.Name.Equals(department.Trim(), StringComparison.OrdinalIgnoreCase));

            query = dept is null
                ? Enumerable.Empty<Employee>()
                : query.Where(e => e.DepartmentId == dept.Id);
        }

        var matched = query.ToList();
        var items = matched.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult<(IReadOnlyList<Employee> Items, int TotalCount)>((items, matched.Count));
    }

    public Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        store.Employees.Add(employee);
        return Task.CompletedTask;
    }

    public void Update(Employee employee)
    {
    }
}
