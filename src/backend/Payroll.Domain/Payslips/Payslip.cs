using Payroll.Domain.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Common;
using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Payslips;

public sealed class Payslip : AggregateRoot
{
    private readonly List<PayComponent> _allowances = [];
    private readonly List<TaxBracketBreakdown> _taxBreakdown = [];
    private readonly List<PayComponent> _otherDeductions = [];

    public Guid EmployeeId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;
    public PayPeriod Period { get; private set; } = null!;
    public Money BaseMonthlySalary { get; private set; } = null!;
    public Money TotalAllowances { get; private set; } = null!;
    public Money GrossSalary { get; private set; } = null!;
    public Money IncomeTax { get; private set; } = null!;
    public decimal SocialInsuranceRate { get; private set; }
    public Money? SocialInsuranceCap { get; private set; }
    public Money SocialInsurance { get; private set; } = null!;
    public Money TotalOtherDeductions { get; private set; } = null!;
    public Money NetSalary { get; private set; } = null!;

    public IReadOnlyList<PayComponent> Allowances => _allowances.AsReadOnly();
    public IReadOnlyList<TaxBracketBreakdown> TaxBreakdown => _taxBreakdown.AsReadOnly();
    public IReadOnlyList<PayComponent> OtherDeductions => _otherDeductions.AsReadOnly();

    private Payslip()
    {
    }

    private Payslip(
        Guid employeeId,
        string fullName,
        string email,
        string department,
        string jobTitle,
        PayPeriod period,
        Money baseMonthlySalary,
        IEnumerable<PayComponent> allowances,
        Money totalAllowances,
        Money grossSalary,
        IEnumerable<TaxBracketBreakdown> taxBreakdown,
        Money incomeTax,
        decimal socialInsuranceRate,
        Money? socialInsuranceCap,
        Money socialInsurance,
        IEnumerable<PayComponent> otherDeductions,
        Money totalOtherDeductions,
        Money netSalary)
    {
        EmployeeId = employeeId;
        FullName = fullName;
        Email = email;
        Department = department;
        JobTitle = jobTitle;
        Period = period;
        BaseMonthlySalary = baseMonthlySalary;
        _allowances.AddRange(allowances);
        TotalAllowances = totalAllowances;
        GrossSalary = grossSalary;
        _taxBreakdown.AddRange(taxBreakdown);
        IncomeTax = incomeTax;
        SocialInsuranceRate = socialInsuranceRate;
        SocialInsuranceCap = socialInsuranceCap;
        SocialInsurance = socialInsurance;
        _otherDeductions.AddRange(otherDeductions);
        TotalOtherDeductions = totalOtherDeductions;
        NetSalary = netSalary;
    }

    public static Payslip Generate(
        Employee employee,
        PayPeriod period,
        PayrollRules rules,
        string? departmentName = null,
        string? jobTitleName = null)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(rules);

        ValidateEmployeeEligibility(employee, period);

        var allowances = employee.Allowances
            .Select(a => new PayComponent(a.Name, a.Amount))
            .ToList();

        var totalAllowances = Money.Sum(allowances.Select(a => a.Amount));
        var grossSalary = employee.BaseMonthlySalary + totalAllowances;

        var taxBreakdown = CalculateProgressiveTaxBreakdown(grossSalary, rules.TaxBrackets);
        var incomeTax = Money.Sum(taxBreakdown.Select(slice => slice.TaxAmount));

        var socialInsurance = rules.SocialInsurance.Calculate(employee.BaseMonthlySalary);

        var mandatoryDeductions = incomeTax + socialInsurance;
        if (mandatoryDeductions > grossSalary)
        {
            throw new DomainException("Mandatory income tax and social insurance exceed gross salary.");
        }

        var otherDeductions = employee.Deductions
            .Select(d => new PayComponent(d.Name, d.Amount))
            .ToList();

        var totalOtherDeductions = Money.Sum(otherDeductions.Select(d => d.Amount));
        var netBeforeOtherDeductions = grossSalary - mandatoryDeductions;

        if (totalOtherDeductions > netBeforeOtherDeductions)
        {
            throw new DomainException(
                "Other deductions cannot exceed remaining net pay after income tax and social insurance.");
        }

        var netSalary = netBeforeOtherDeductions - totalOtherDeductions;

        return new Payslip(
            employee.Id,
            employee.FullName,
            employee.Email.Value,
            departmentName ?? employee.Department?.Name ?? string.Empty,
            jobTitleName ?? employee.JobTitle?.Title ?? string.Empty,
            period,
            employee.BaseMonthlySalary,
            allowances,
            totalAllowances,
            grossSalary,
            taxBreakdown,
            incomeTax,
            rules.SocialInsurance.Rate,
            rules.SocialInsurance.Cap,
            socialInsurance,
            otherDeductions,
            totalOtherDeductions,
            netSalary);
    }

    private static void ValidateEmployeeEligibility(Employee employee, PayPeriod period)
    {
        if (employee.IsDeleted)
        {
            throw new DomainException("Cannot generate a payslip for a deleted employee.");
        }

        if (employee.Status != EmployeeStatus.Active)
        {
            throw new DomainException("Cannot generate a payslip for an inactive employee.");
        }

        var hirePeriod = PayPeriod.FromDate(employee.HireDate);
        if (period < hirePeriod)
        {
            throw new DomainException(
                $"Cannot generate a payslip for period '{period}' prior to employee hire month '{hirePeriod}'.");
        }
    }

    private static List<TaxBracketBreakdown> CalculateProgressiveTaxBreakdown(
        Money grossSalary,
        IReadOnlyList<TaxBracket> brackets)
    {
        var breakdown = new List<TaxBracketBreakdown>();

        foreach (var bracket in brackets)
        {
            if (grossSalary <= bracket.LowerBound)
            {
                break;
            }

            var ceiling = bracket.UpperBound is not null && grossSalary > bracket.UpperBound
                ? bracket.UpperBound
                : grossSalary;

            var taxableAmount = ceiling - bracket.LowerBound;
            var taxAmount = Money.Create(taxableAmount.Amount * bracket.Rate);

            breakdown.Add(new TaxBracketBreakdown(
                bracket.LowerBound,
                bracket.UpperBound,
                bracket.Rate,
                taxableAmount,
                taxAmount));
        }

        return breakdown;
    }
}
