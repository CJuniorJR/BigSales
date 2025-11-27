using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BigSales.Infra.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Exemplo: registrar DbContext, repositórios, fila, etc

        // var connectionString = configuration.GetConnectionString("DefaultConnection");
        // services.AddDbContext<AppDbContext>(options =>
        //     options.UseSqlServer(connectionString));

        // services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}