using Payroll.SharedKernel.Common;

namespace Payroll.SharedKernel.UnitTests.Common;

public class AggregateRootTests
{
    private sealed class TestGuidAggregate : AggregateRoot
    {
        public TestGuidAggregate()
        {
        }

        public TestGuidAggregate(Guid id) : base(id)
        {
        }
    }

    private sealed class TestStringAggregate : AggregateRoot<string>
    {
        public TestStringAggregate(string id) : base(id)
        {
        }
    }

    [Fact]
    public void Constructor_DefaultGuidAggregate_GeneratesNonEmptyGuidId()
    {
        var aggregate = new TestGuidAggregate();

        Assert.NotEqual(Guid.Empty, aggregate.Id);
    }

    [Fact]
    public void Constructor_ExplicitGuidId_PreservesProvidedId()
    {
        var expectedId = Guid.NewGuid();

        var aggregate = new TestGuidAggregate(expectedId);

        Assert.Equal(expectedId, aggregate.Id);
    }

    [Fact]
    public void Constructor_CustomStringId_PreservesProvidedId()
    {
        var aggregate = new TestStringAggregate("EMP-001");

        Assert.Equal("EMP-001", aggregate.Id);
    }
}
