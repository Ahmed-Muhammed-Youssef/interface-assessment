using Payroll.Domain.Payslips.ValueObjects;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.UnitTests.Payslips.ValueObjects;

public class PayPeriodTests
{
    [Fact]
    public void Parse_WithValidYearMonth_ReturnsFormattedPayPeriod()
    {
        var period = PayPeriod.Parse(" 2026-03 ");

        Assert.Equal(2026, period.Year);
        Assert.Equal(3, period.Month);
        Assert.Equal("2026-03", period.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2026-3")]
    [InlineData("03-2026")]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    public void Parse_WithInvalidInput_ThrowsDomainException(string? input)
    {
        Assert.Throws<DomainException>(() => PayPeriod.Parse(input));
    }

    [Fact]
    public void ComparisonOperators_WithChronologicalPeriods_OrderCorrectly()
    {
        var feb = PayPeriod.Parse("2026-02");
        var mar = PayPeriod.Parse("2026-03");

        Assert.True(feb < mar);
        Assert.True(mar > feb);
        Assert.True(feb <= PayPeriod.Create(2026, 2));
    }
}
