using Payroll.SharedKernel.ValueObjects;

namespace Payroll.Domain.Payslips.ValueObjects;

public sealed record PayComponent(string Name, Money Amount);
