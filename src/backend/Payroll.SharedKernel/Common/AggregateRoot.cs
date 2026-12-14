namespace Payroll.SharedKernel.Common;

public abstract class AggregateRoot<TId> : BaseEntity<TId>
    where TId : notnull
{
    protected AggregateRoot()
    {
    }

    protected AggregateRoot(TId id) : base(id)
    {
    }
}

public abstract class AggregateRoot : AggregateRoot<Guid>
{
    protected AggregateRoot() : base(Guid.NewGuid())
    {
    }

    protected AggregateRoot(Guid id) : base(id)
    {
    }
}
