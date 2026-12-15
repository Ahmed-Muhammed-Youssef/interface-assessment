using Payroll.Domain;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Repositories;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.Employees.UpdateEmployee;

public sealed class UpdateEmployeeHandler(
    IEmployeeRepository employeeRepository,
    IDepartmentRepository departmentRepository,
    IJobTitleRepository jobTitleRepository,
    IUnitOfWork unitOfWork,
    TimeProvider? timeProvider = null)
{
    public async Task<Result<EmployeeResponse>> HandleAsync(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = await employeeRepository.GetByIdAsync(command.Id, cancellationToken);
        if (employee is null)
        {
            return EmployeeErrors.NotFound(command.Id);
        }

        try
        {
            var email = Email.Create(command.Email);
            var salary = Money.FromPositive(command.BaseMonthlySalary, "Base monthly salary");
            var departmentCandidate = Department.Create(command.Department);
            var jobTitleCandidate = JobTitle.Create(command.JobTitle);
            var currentDate = ClientDateResolver.ResolveToday(command.ClientTimeZoneId, timeProvider);

            var allowances = command.Allowances?
                .Select(a => (a.Name, Money.FromPositive(a.Amount, "Allowance amount")))
                .ToList();

            var deductions = command.Deductions?
                .Select(d => (d.Name, Money.FromPositive(d.Amount, "Deduction amount")))
                .ToList();

            if (await employeeRepository.ExistsByEmailAsync(email, excludeEmployeeId: command.Id, cancellationToken))
            {
                return EmployeeErrors.DuplicateEmail(email.Value);
            }

            var department = await departmentRepository.GetOrCreateAsync(
                departmentCandidate,
                cancellationToken);

            var jobTitle = await jobTitleRepository.GetOrCreateAsync(
                jobTitleCandidate,
                cancellationToken);

            employee.UpdateDetails(
                command.FullName,
                email,
                jobTitle.Id,
                department.Id,
                command.HireDate,
                currentDate);

            employee.UpdateBaseMonthlySalary(salary);

            if (command.Status.HasValue)
            {
                employee.ChangeStatus(command.Status.Value);
            }

            if (allowances is not null)
            {
                employee.SetAllowances(allowances);
            }

            if (deductions is not null)
            {
                employee.SetDeductions(deductions);
            }

            employeeRepository.Update(employee);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToResponse(jobTitle.Title, department.Name);
        }
        catch (DomainException ex)
        {
            return EmployeeErrors.Validation(ex.Message);
        }
    }
}
