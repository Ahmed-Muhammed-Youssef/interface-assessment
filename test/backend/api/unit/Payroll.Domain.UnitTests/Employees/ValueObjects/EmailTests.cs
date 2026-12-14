using Payroll.Domain.Employees.ValueObjects;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.UnitTests.Employees.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Create_WithValidEmail_NormalizesTrimmedLowercaseValue()
    {
        var email = Email.Create("  Jane.Doe@Example.COM  ");

        Assert.Equal("jane.doe@example.com", email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespace_ThrowsDomainException(string rawEmail)
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(rawEmail));

        Assert.Equal("Email is required.", exception.Message);
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("missing-domain@")]
    [InlineData("@missing-local.com")]
    [InlineData("user@nodot")]
    [InlineData("user name@example.com")]
    public void Create_WithInvalidFormat_ThrowsDomainException(string rawEmail)
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(rawEmail));

        Assert.Equal("Email format is invalid.", exception.Message);
    }

    [Fact]
    public void Create_ExceedingMaxLength_ThrowsDomainException()
    {
        var localPart = new string('a', 245);
        var tooLongEmail = $"{localPart}@example.com";

        var exception = Assert.Throws<DomainException>(() => Email.Create(tooLongEmail));

        Assert.Equal($"Email cannot exceed {Email.MaxLength} characters.", exception.Message);
    }

    [Fact]
    public void Equality_WithSameNormalizedAddress_ReturnsTrue()
    {
        var first = Email.Create("Alice@Company.com");
        var second = Email.Create("alice@company.com");

        Assert.Equal(first, second);
    }
}
