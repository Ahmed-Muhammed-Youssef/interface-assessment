using Payroll.Domain.Employees.Repositories;
using Payroll.SharedKernel.Results;

namespace Payroll.Application.Employees.ListEmployees;

public sealed class ListEmployeesHandler(IEmployeeRepository employeeRepository)
{
    public const int MaxPageSize = 100;

    public async Task<Result<PagedResponse<EmployeeResponse>>> HandleAsync(
        ListEmployeesQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : Math.Min(query.PageSize, MaxPageSize);

        var (items, totalCount) = await employeeRepository.GetPagedAsync(
            page,
            pageSize,
            query.Search,
            query.Status,
            query.Department,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResponse<EmployeeResponse>(
            items.Select(e => e.ToResponse()).ToList(),
            page,
            pageSize,
            totalCount,
            totalPages);
    }
}
