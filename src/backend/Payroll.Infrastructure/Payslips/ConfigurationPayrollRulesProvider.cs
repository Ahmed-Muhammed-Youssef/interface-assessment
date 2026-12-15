using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Payroll.Application.Payslips;
using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Infrastructure.Payslips;

internal sealed class PayrollRulesOptionsSetup(IConfiguration configuration)
    : IConfigureOptions<PayrollRulesOptions>
{
    public void Configure(PayrollRulesOptions options)
    {
        var section = configuration.GetSection(PayrollRulesOptions.SectionName);

        options.TaxBrackets.Clear();
        foreach (var bracketSection in section.GetSection(nameof(PayrollRulesOptions.TaxBrackets)).GetChildren())
        {
            var lowerRaw = bracketSection[nameof(TaxBracketOption.LowerBound)];
            var upperRaw = bracketSection[nameof(TaxBracketOption.UpperBound)];
            var rateRaw = bracketSection[nameof(TaxBracketOption.Rate)];

            options.TaxBrackets.Add(new TaxBracketOption
            {
                LowerBound = decimal.TryParse(lowerRaw, System.Globalization.CultureInfo.InvariantCulture, out var lower)
                    ? lower
                    : -1m,
                UpperBound = string.IsNullOrWhiteSpace(upperRaw)
                    ? null
                    : decimal.TryParse(upperRaw, System.Globalization.CultureInfo.InvariantCulture, out var upper)
                        ? upper
                        : -1m,
                Rate = decimal.TryParse(rateRaw, System.Globalization.CultureInfo.InvariantCulture, out var rate)
                    ? rate
                    : -1m
            });
        }

        var insuranceSection = section.GetSection(nameof(PayrollRulesOptions.SocialInsurance));
        var insuranceRateRaw = insuranceSection[nameof(SocialInsuranceOption.Rate)];
        var insuranceCapRaw = insuranceSection[nameof(SocialInsuranceOption.Cap)];

        var parsedInsuranceRate = decimal.TryParse(
            insuranceRateRaw,
            System.Globalization.CultureInfo.InvariantCulture,
            out var insRate)
            ? insRate
            : -1m;

        decimal? parsedInsuranceCap = string.IsNullOrWhiteSpace(insuranceCapRaw)
            ? null
            : decimal.TryParse(insuranceCapRaw, System.Globalization.CultureInfo.InvariantCulture, out var insCap)
                ? insCap
                : -1m;

        options.SocialInsurance.Rate = parsedInsuranceRate;
        options.SocialInsurance.Cap = parsedInsuranceCap;
    }
}

internal sealed class PayrollRulesOptionsValidator : IValidateOptions<PayrollRulesOptions>
{
    public ValidateOptionsResult Validate(string? name, PayrollRulesOptions options)
    {
        try
        {
            _ = options.ToDomain();
            return ValidateOptionsResult.Success;
        }
        catch (DomainException ex)
        {
            return ValidateOptionsResult.Fail(ex.Message);
        }
    }
}

internal sealed class ConfigurationPayrollRulesProvider(
    IOptionsMonitor<PayrollRulesOptions> optionsMonitor) : IPayrollRulesProvider
{
    public PayrollRules GetCurrentRules() => optionsMonitor.CurrentValue.ToDomain();
}
