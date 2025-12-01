using BigSales.Domain.Repositories.Interfaces;
using BigSales.Infra.Events;
using BigSales.Infra.Persistence;
using BigSales.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BigSales.Infra.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database configuration
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

        //Repository registrations
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}