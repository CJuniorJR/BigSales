using Microsoft.Extensions.DependencyInjection;

namespace BigSales.Application.DependecyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar use cases, handlers, validators, etc
        // services.AddScoped<ICreateOrderUseCase, CreateOrderUseCase>();

        return services;
    }
}