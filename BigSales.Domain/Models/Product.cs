using BigSales.Domain.Common;
using BigSales.Domain.Events;

namespace BigSales.Domain.Models;

public class Product : AuditableEntity<Guid>
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }

    public Product(string name, string description, decimal price, int stock) : base(Guid.NewGuid())
    {
        Update(name, description, price, stock);
        IsActive = true;

        AddDomainEvent(new ProductCreatedEvent(Id, Name));
    }

    public void Update(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(price));

        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative", nameof(stock));

        Name = name;
        Description = description;
        Price = price;
        Stock = stock;

        SetUpdated();
    }

    public void Deactivate() => IsActive = false;
}
