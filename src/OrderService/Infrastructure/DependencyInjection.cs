using Flagsmith;
using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions.Events;
using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Abstractions.Payments;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Infrastructure.Events;
using OrderService.Infrastructure.FeatureFlags;
using OrderService.Infrastructure.Payments;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Projections;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Flagsmith istemcisi uygulama başında BİR KEZ oluşturulur.
        // Local evaluation: kurallar 5 sn'de bir indirilir, değerlendirme bellekte yapılır.
        services.AddSingleton(new FlagsmithClient(new FlagsmithConfiguration
        {
            ApiUri = new Uri(configuration["FLAGSMITH_API_URL"] ?? "http://localhost:8000/api/v1/"),
            EnvironmentKey = configuration["FLAGSMITH_SERVER_KEY"]
                             ?? throw new InvalidOperationException("FLAGSMITH_SERVER_KEY is not set"),
            EnableLocalEvaluation = true,
            EnvironmentRefreshInterval = TimeSpan.FromSeconds(5),
        }));
        services.AddSingleton<IFeatureFlagService, FlagsmithFeatureFlagService>();

        // İki ödeme servisi: aynı sözleşme, farklı adres. Hangisine gidileceğine PaymentServiceRouter karar verir.
        services.AddHttpClient(PaymentServiceNames.PaymentService, client =>
            client.BaseAddress = new Uri(configuration["PAYMENT_SERVICE_URL"] ?? "http://localhost:5002/"));
        services.AddHttpClient(PaymentServiceNames.BillingService, client =>
            client.BaseAddress = new Uri(configuration["BILLING_SERVICE_URL"] ?? "http://localhost:5003/"));
        services.AddSingleton<IPaymentServiceClient, PaymentServiceRouter>();

        // Müşteriler ve siparişler PostgreSQL'de (docker-compose: commerce-db).
        services.AddDbContextFactory<CommerceDbContext>(options => options
            .UseNpgsql(configuration.GetConnectionString("Commerce")
                       ?? throw new InvalidOperationException("ConnectionStrings:Commerce is not set"))
            .UseSnakeCaseNamingConvention());
        services.AddSingleton<IOrderCommandRepository, PostgresOrderCommandRepository>();
        services.AddSingleton<IOrderQueryRepository, PostgresOrderQueryRepository>();
        services.AddSingleton<ICustomerQueryRepository, PostgresCustomerQueryRepository>();

        services.AddSingleton<InMemoryEventBus>();
        services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<InMemoryEventBus>());
        services.AddHostedService<OrderQueryModelProjection>();

        return services;
    }
}
