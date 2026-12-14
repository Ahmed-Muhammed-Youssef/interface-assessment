using Payroll.SharedKernel.Common;

namespace Payroll.SharedKernel.UnitTests.Common;

public class BaseEntityTests
{
    private sealed class TestGuidEntity : BaseEntity
    {
        public TestGuidEntity()
        {
        }

        public TestGuidEntity(Guid id) : base(id)
        {
        }

        public void Touch() => MarkUpdated();
    }

    private sealed class TestIntEntity : BaseEntity<int>
    {
        public TestIntEntity(int id) : base(id)
        {
        }
    }

    [Fact]
    public void Constructor_DefaultGuidEntity_GeneratesNonEmptyGuidId()
    {
        var entity = new TestGuidEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Null(entity.UpdatedAtUtc);
    }

    [Fact]
    public void Constructor_ExplicitGuidId_PreservesProvidedId()
    {
        var expectedId = Guid.NewGuid();

        var entity = new TestGuidEntity(expectedId);

        Assert.Equal(expectedId, entity.Id);
    }

    [Fact]
    public void Constructor_CustomIdType_PreservesProvidedId()
    {
        var entity = new TestIntEntity(42);

        Assert.Equal(42, entity.Id);
    }

    [Fact]
    public void MarkUpdated_WhenCalled_SetsUpdatedAtUtc()
    {
        var entity = new TestGuidEntity();

        entity.Touch();

        Assert.NotNull(entity.UpdatedAtUtc);
    }
}
