using BillingService.Application.Abstractions.Events;
using BillingService.Application.Abstractions.Persistence;
using BillingService.Infrastructure.Events;
using BillingService.Infrastructure.Persistence;
using BillingService.Infrastructure.Projections;

namespace BillingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPaymentCommandRepository, InMemoryPaymentCommandRepository>();
        services.AddSingleton<IPaymentQueryRepository, InMemoryPaymentQueryRepository>();

        services.AddSingleton<InMemoryEventBus>();
        services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<InMemoryEventBus>());
        services.AddHostedService<PaymentQueryModelProjection>();

        return services;
    }
}
