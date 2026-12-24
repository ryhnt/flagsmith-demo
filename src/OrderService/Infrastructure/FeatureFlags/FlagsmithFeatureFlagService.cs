using Flagsmith;
using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Common;

namespace OrderService.Infrastructure.FeatureFlags;

// Flagsmith'e bağımlı TEK sınıf. Sağlayıcı değişirse sadece bu sınıf değişir.
// Flag okunamazsa varsayılan değer döner: uygulama Flagsmith yüzünden hata vermez.
public sealed class FlagsmithFeatureFlagService(FlagsmithClient client, ILogger<FlagsmithFeatureFlagService> logger)
    : IFeatureFlagService
{
    public async Task<bool> IsEnabledAsync(string flagKey, UserContext user)
    {
        try
        {
            var flags = await client.GetIdentityFlags(user.Id, ToTraits(user), true);
            return await flags.IsFeatureEnabled(flagKey);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not evaluate flag {FlagKey}, falling back to disabled", flagKey);
            return false;
        }
    }

    public async Task<string?> GetValueAsync(string flagKey, UserContext user, string? defaultValue = null)
    {
        try
        {
            var flags = await client.GetIdentityFlags(user.Id, ToTraits(user), true);
            return (await flags.GetFeatureValue(flagKey))?.ToString() ?? defaultValue;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not read value of flag {FlagKey}, falling back to default", flagKey);
            return defaultValue;
        }
    }

    // Senkron kod için güvenli kalıp: .Result / .Wait() yerine Task.Run ile thread pool'da çalıştırıp beklemek.
    // Eski ASP.NET'te .Result doğrudan çağrılırsa SynchronizationContext yüzünden deadlock olabilir.
    public bool IsEnabled(string flagKey, UserContext user) =>
        Task.Run(() => IsEnabledAsync(flagKey, user)).GetAwaiter().GetResult();

    private static List<ITrait> ToTraits(UserContext user) => [new Trait("plan", user.Plan, false)];
}
