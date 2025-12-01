namespace BigSales.Domain.Common;

public abstract class AuditableEntity<TId> : Entity<TId> where TId : notnull
{
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected AuditableEntity() : base()
    {
        CreatedAt = DateTime.UtcNow;
    }

    protected AuditableEntity(TId id) : base(id)
    {
        CreatedAt = DateTime.UtcNow;
    }

    protected void SetUpdated() => UpdatedAt = DateTime.UtcNow;
}
