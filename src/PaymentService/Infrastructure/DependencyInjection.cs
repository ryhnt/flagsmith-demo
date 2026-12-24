using Flagsmith;
using PaymentService.Application.Abstractions.Events;
using PaymentService.Application.Abstractions.FeatureFlags;
using PaymentService.Application.Abstractions.Persistence;
using PaymentService.Infrastructure.Events;
using PaymentService.Infrastructure.FeatureFlags;
using PaymentService.Infrastructure.Persistence;
using PaymentService.Infrastructure.Projections;

namespace PaymentService.Infrastructure;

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

        services.AddSingleton<IPaymentCommandRepository, InMemoryPaymentCommandRepository>();
        services.AddSingleton<IPaymentQueryRepository, InMemoryPaymentQueryRepository>();

        services.AddSingleton<InMemoryEventBus>();
        services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<InMemoryEventBus>());
        services.AddHostedService<PaymentQueryModelProjection>();

        return services;
    }
}
