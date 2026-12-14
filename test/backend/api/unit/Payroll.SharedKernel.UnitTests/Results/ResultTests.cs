using Payroll.SharedKernel.Results;

namespace Payroll.SharedKernel.UnitTests.Results;

public class ResultTests
{
    [Fact]
    public void Success_WithoutValue_SetsIsSuccessTrueAndErrorNone()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_WithError_SetsIsFailureTrueAndExposesError()
    {
        var error = Error.NotFound("Employee.NotFound", "Not found.");

        Result<string> result = error;

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void Success_WithValue_ExposesValue()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }
}
