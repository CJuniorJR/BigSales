using BigSales.Domain.Common;
using BigSales.Domain.Models;
using BigSales.Infra.Events;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BigSales.Infra.Persistence;

public class AppDbContext : DbContext
{
    private readonly IDomainEventDispatcher? _dispatcher;

    public AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventDispatcher? dispatcher = null)
        : base(options)
    {
        _dispatcher = dispatcher;
    }

    public DbSet<Product> Products => Set<Product>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);

        Console.WriteLine($"[DBG] SaveChangesAsync called. Dispatcher null? {_dispatcher == null}");

        if (_dispatcher != null)
        {
            // coleta events de todas as entidades no ChangeTracker via reflexão
            var domainEvents = new List<BigSales.Domain.Common.IDomainEvent>();
            var entitiesWithEvents = new List<object>();

            foreach (var entry in ChangeTracker.Entries())
            {
                var entity = entry.Entity;
                if (entity == null) continue;

                // procura a propriedade pública 'DomainEvents'
                var prop = entity.GetType().GetProperty("DomainEvents", BindingFlags.Public | BindingFlags.Instance);
                if (prop == null) continue;

                var value = prop.GetValue(entity);
                if (value is IEnumerable<BigSales.Domain.Common.IDomainEvent> events)
                {
                    var evList = events.ToList();
                    if (evList.Count > 0)
                    {
                        domainEvents.AddRange(evList);
                        entitiesWithEvents.Add(entity);
                    }
                }
            }

            Console.WriteLine($"[DBG] Reflection: found {entitiesWithEvents.Count} entities and {domainEvents.Count} domain events.");

            if (domainEvents.Count > 0)
            {
                // publica via dispatcher (que usa IMediator internamente)
                await _dispatcher.DispatchAsync(domainEvents, cancellationToken);
                Console.WriteLine("[DBG] Dispatched events.");

                // limpa os eventos chamando ClearDomainEvents() por reflexão
                foreach (var entity in entitiesWithEvents)
                {
                    var clearMethod = entity.GetType().GetMethod("ClearDomainEvents", BindingFlags.Public | BindingFlags.Instance);
                    if (clearMethod != null)
                    {
                        clearMethod.Invoke(entity, null);
                    }
                }
            }
        }

        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");

            entity.HasKey(p => p.Id);
            // Pois geramos Id manualmente
            entity.Property(p => p.Id).ValueGeneratedNever();

            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.Property(p => p.Price).HasColumnType("numeric(18,2)");
            entity.Property(p => p.Stock);
            entity.Property(p => p.IsActive).HasDefaultValue(true);

            entity.Property(p => p.CreatedAt).IsRequired();
            entity.Property(p => p.UpdatedAt);
        });
    }
}
