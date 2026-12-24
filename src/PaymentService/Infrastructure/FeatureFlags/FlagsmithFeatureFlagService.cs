using Flagsmith;
using PaymentService.Application.Abstractions.FeatureFlags;
using PaymentService.Application.Common;

namespace PaymentService.Infrastructure.FeatureFlags;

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

    private static List<ITrait> ToTraits(UserContext user) => [new Trait("plan", user.Plan, false)];
}
