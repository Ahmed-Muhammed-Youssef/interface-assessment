using Payroll.Domain;
using Payroll.Domain.Employees.Repositories;
using Payroll.SharedKernel.Results;

namespace Payroll.Application.Employees.DeleteEmployee;

public sealed class DeleteEmployeeHandler(
    IEmployeeRepository employeeRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<Result> HandleAsync(
        DeleteEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(command.Id, cancellationToken);
        if (employee is null)
        {
            return EmployeeErrors.NotFound(command.Id);
        }

        employee.SoftDelete();
        employeeRepository.Update(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
