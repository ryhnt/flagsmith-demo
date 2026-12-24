using OrderService.Application.Common;

namespace OrderService.Application.Abstractions.FeatureFlags;

// Uygulama katmanı flag'leri sadece bu arayüzle bilir; Flagsmith Infrastructure'da kalır.
public interface IFeatureFlagService
{
    Task<bool> IsEnabledAsync(string flagKey, UserContext user);

    Task<string?> GetValueAsync(string flagKey, UserContext user, string? defaultValue = null);

    // Eski ASP.NET MVC (.NET Framework) projelerindeki senkron kod için.
    bool IsEnabled(string flagKey, UserContext user);
}
