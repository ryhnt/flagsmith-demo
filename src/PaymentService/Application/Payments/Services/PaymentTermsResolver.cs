using System.Globalization;
using PaymentService.Application.Abstractions.FeatureFlags;
using PaymentService.Application.Common;
using PaymentService.Domain.Payments;

namespace PaymentService.Application.Payments.Services;

// Sağlayıcı ve komisyon kararı tek yerde: hem command hem query bu sınıfı kullanır.
public sealed class PaymentTermsResolver(IFeatureFlagService featureFlags)
{
    private const decimal DefaultCommissionRate = 2.5m;

    public async Task<PaymentTerms> ResolveAsync(UserContext user)
    {
        var provider = await featureFlags.IsEnabledAsync(FeatureFlagKeys.NewProvider, user)
            ? PaymentProvider.NewPay
            : PaymentProvider.LegacyBank;

        var rateValue = await featureFlags.GetValueAsync(FeatureFlagKeys.CommissionRate, user);
        var commissionRate = decimal.TryParse(rateValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var rate)
            ? rate
            : DefaultCommissionRate;

        return new PaymentTerms(provider, commissionRate);
    }
}
