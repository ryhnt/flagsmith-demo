using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Abstractions.Payments;
using OrderService.Application.Common;
using Microsoft.Extensions.Logging;

namespace OrderService.Infrastructure.Payments;

// Ödeme çağrısının hangi servise gideceğine karar veren TEK yer.
// order.use-billing-service açık olan kullanıcılar → BillingService, diğerleri → PaymentService.
// Flag kapatılınca (kill switch) tüm trafik birkaç saniye içinde PaymentService'e döner; deploy gerekmez.
public sealed class PaymentServiceRouter(
    IHttpClientFactory httpClientFactory,
    IFeatureFlagService featureFlags,
    ILogger<PaymentServiceRouter> logger)
    : IPaymentServiceClient
{
    public async Task<PaymentReceipt> ProcessPaymentAsync(Guid orderId, decimal amount, UserContext user,
        CancellationToken cancellationToken = default)
    {
        var client = await SelectAsync(user);

        // Sadece siparişlerde loglanır; dashboard önizlemeleri (GetPaymentTermsAsync) loglanmaz.
        logger.LogInformation("Sipariş {OrderId} ({CustomerId}) ödemesi {PaymentService} servisine yönlendirildi",
            orderId, user.Id, client.ServiceName);

        return await client.ProcessPaymentAsync(orderId, amount, user, cancellationToken);
    }

    public async Task<PaymentTerms> GetPaymentTermsAsync(UserContext user, CancellationToken cancellationToken = default) =>
        await (await SelectAsync(user)).GetPaymentTermsAsync(user, cancellationToken);

    private async Task<PaymentServiceClient> SelectAsync(UserContext user)
    {
        var serviceName = await featureFlags.IsEnabledAsync(FeatureFlagKeys.UseBillingService, user)
            ? PaymentServiceNames.BillingService
            : PaymentServiceNames.PaymentService;

        return new PaymentServiceClient(httpClientFactory.CreateClient(serviceName), serviceName);
    }
}
