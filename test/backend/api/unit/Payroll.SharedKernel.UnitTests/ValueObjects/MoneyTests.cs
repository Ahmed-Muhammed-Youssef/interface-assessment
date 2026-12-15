using Payroll.SharedKernel.Exceptions;
using Payroll.SharedKernel.ValueObjects;

namespace Payroll.SharedKernel.UnitTests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Create_WithValidAmount_RoundsToTwoDecimalPlacesAwayFromZero()
    {
        var money = Money.Create(1234.565m);

        Assert.Equal(1234.57m, money.Amount);
    }

    [Fact]
    public void Create_WithNegativeAmount_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() => Money.Create(-0.01m));

        Assert.Equal("Amount cannot be negative.", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void FromPositive_WithZeroOrNegativeAmount_ThrowsDomainException(decimal amount)
    {
        var exception = Assert.Throws<DomainException>(() => Money.FromPositive(amount, "Base monthly salary"));

        Assert.Equal("Base monthly salary must be greater than zero.", exception.Message);
    }

    [Fact]
    public void FromPositive_WithPositiveAmount_ReturnsRoundedMoney()
    {
        var salary = Money.FromPositive(5000.125m);

        Assert.Equal(5000.13m, salary.Amount);
    }

    [Fact]
    public void Sum_WithMultipleMoneyValues_ReturnsTotalMoney()
    {
        var total = Money.Sum([Money.Create(200m), Money.Create(500.25m)]);

        Assert.Equal(Money.Create(700.25m), total);
    }

    [Fact]
    public void AdditionOperator_WithTwoMoneyValues_SumsAmounts()
    {
        var total = Money.Create(1000m) + Money.Create(250.50m);

        Assert.Equal(Money.Create(1250.50m), total);
    }
}
