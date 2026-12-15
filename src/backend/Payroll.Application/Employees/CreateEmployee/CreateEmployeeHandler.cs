using Payroll.Domain;
using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Entities;
using Payroll.Domain.Employees.Repositories;
using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.Results;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Application.Employees.CreateEmployee;

public sealed class CreateEmployeeHandler(
    IEmployeeRepository employeeRepository,
    IDepartmentRepository departmentRepository,
    IJobTitleRepository jobTitleRepository,
    IUnitOfWork unitOfWork,
    TimeProvider? timeProvider = null)
{
    public async Task<Result<EmployeeResponse>> HandleAsync(
        CreateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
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

            if (await employeeRepository.ExistsByEmailAsync(email, cancellationToken: cancellationToken))
            {
                return EmployeeErrors.DuplicateEmail(email.Value);
            }

            var department = await departmentRepository.GetOrCreateAsync(
                departmentCandidate,
                cancellationToken);

            var jobTitle = await jobTitleRepository.GetOrCreateAsync(
                jobTitleCandidate,
                cancellationToken);

            var employee = Employee.Create(
                command.FullName,
                email,
                jobTitle.Id,
                department.Id,
                command.HireDate,
                salary,
                command.Status,
                currentDate,
                allowances,
                deductions);

            await employeeRepository.AddAsync(employee, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToResponse(jobTitle.Title, department.Name);
        }
        catch (DomainException ex)
        {
            return EmployeeErrors.Validation(ex.Message);
        }
    }
}
