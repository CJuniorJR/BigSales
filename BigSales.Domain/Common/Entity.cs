namespace BigSales.Domain.Common;

public abstract class Entity<TId> where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    // Domain events
    private List<IDomainEvent>? _domainEvents;
    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
    _domainEvents != null
        ? _domainEvents.AsReadOnly()
        : Array.Empty<IDomainEvent>();


    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents ??= new List<IDomainEvent>();
        _domainEvents.Add(domainEvent);
    }

    protected void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents?.Remove(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents?.Clear();
    }

    protected Entity() { }

    protected Entity(TId id)
    {
        Id = id;
    }

    public bool IsTransient()
    {
        if (Id is Guid gid) return gid == Guid.Empty;
        if (Id is int ii) return ii == 0;
        return Id is null;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Entity<TId> other) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        if (IsTransient() || other.IsTransient()) return false;
        return Id!.Equals(other.Id);
    }

    public override int GetHashCode()
    {
        return IsTransient() ? base.GetHashCode() : Id!.GetHashCode();
    }

    public static bool operator ==(Entity<TId>? a, Entity<TId>? b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Entity<TId>? a, Entity<TId>? b) => !(a == b);
}
