using BigSales.Domain.Common;

namespace BigSales.Infra.Events;

public interface IDomainEventDispatcher
{
    // Publica os eventos recebidos
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
