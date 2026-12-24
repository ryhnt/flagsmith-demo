namespace OrderService.Application.Abstractions.FeatureFlags;

// Bu servisin kullandığı flag'ler. İsimlendirme sözleşmesi: <servis>.<özellik>
public static class FeatureFlagKeys
{
    public const string NewCheckout = "order.new-checkout";

    // Açık olan kullanıcıların ödemeleri PaymentService yerine BillingService'e gider.
    public const string UseBillingService = "order.use-billing-service";
}
