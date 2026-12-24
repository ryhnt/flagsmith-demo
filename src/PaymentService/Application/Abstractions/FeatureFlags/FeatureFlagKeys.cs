namespace PaymentService.Application.Abstractions.FeatureFlags;

// Bu servisin kullandığı flag'ler. İsimlendirme sözleşmesi: <servis>.<özellik>
public static class FeatureFlagKeys
{
    public const string NewProvider = "payment.new-provider";
    public const string CommissionRate = "payment.commission-rate";
}
