using BigSales.Domain.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BigSales.Application.Products.Events;

public class ProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
{
    // injete serviços, repositórios, clients, etc.
    public ProductCreatedEventHandler()
    {
    }

    public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        // exemplo simples: log, push para fila, etc.
        Console.WriteLine($"Product created: {notification.ProductId} - {notification.Name}");
        return Task.CompletedTask;
    }
}
