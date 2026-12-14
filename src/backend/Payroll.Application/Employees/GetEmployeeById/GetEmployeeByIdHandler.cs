using Payroll.Domain.Employees.Repositories;
using Payroll.SharedKernel.Results;

namespace Payroll.Application.Employees.GetEmployeeById;

public sealed class GetEmployeeByIdHandler(IEmployeeRepository employeeRepository)
{
    public async Task<Result<EmployeeResponse>> HandleAsync(
        GetEmployeeByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(query.Id, cancellationToken);

        return employee is null
            ? EmployeeErrors.NotFound(query.Id)
            : employee.ToResponse();
    }
}
