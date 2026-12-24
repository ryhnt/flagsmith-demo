using PaymentService.Application.Common;

namespace PaymentService.Application.Abstractions.FeatureFlags;

// Uygulama katmanı flag'leri sadece bu arayüzle bilir; Flagsmith Infrastructure'da kalır.
public interface IFeatureFlagService
{
    Task<bool> IsEnabledAsync(string flagKey, UserContext user);

    Task<string?> GetValueAsync(string flagKey, UserContext user, string? defaultValue = null);
}
