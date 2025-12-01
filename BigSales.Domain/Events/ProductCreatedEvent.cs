using BigSales.Domain.Common;

namespace BigSales.Domain.Events;

public sealed class ProductCreatedEvent : IDomainEvent
{
    public Guid ProductId { get; }
    public string Name { get; }

    public ProductCreatedEvent(Guid productId, string name)
    {
        ProductId = productId;
        Name = name;
    }
}
