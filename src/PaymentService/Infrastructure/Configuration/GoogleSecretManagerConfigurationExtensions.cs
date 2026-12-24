using Google.Cloud.SecretManager.V1;

namespace PaymentService.Infrastructure.Configuration;

// Açılışta gizli bilgileri Google Secret Manager'dan okuyup uygulama ayarlarına ekler.
// Kodun geri kalanı değeri yine aynı anahtardan (ör. FLAGSMITH_SERVER_KEY) okur, nereden geldiğini bilmez.
// GOOGLE_CLOUD_PROJECT tanımlı değilse hiçbir şey yapmaz: değer ortam değişkeninden (.env) gelir.
public static class GoogleSecretManagerConfigurationExtensions
{
    // Ayar anahtarı → Secret Manager'daki secret adı
    private static readonly Dictionary<string, string> Secrets = new()
    {
        ["FLAGSMITH_SERVER_KEY"] = "flagsmith-server-key",
    };

    public static ConfigurationManager AddGoogleSecretManager(this ConfigurationManager configuration)
    {
        var projectId = configuration["GOOGLE_CLOUD_PROJECT"];
        if (string.IsNullOrWhiteSpace(projectId))
            return configuration;

        // Yerelde: gcloud auth application-default login ile alınan kimlik.
        // Cloud Run'da: servisin kendi kimliği. Kodda fark yok.
        var client = SecretManagerServiceClient.Create();

        var values = Secrets.ToDictionary(
            secret => secret.Key,
            secret => (string?)client
                .AccessSecretVersion(new SecretVersionName(projectId, secret.Value, "latest"))
                .Payload.Data.ToStringUtf8());

        configuration.AddInMemoryCollection(values);
        return configuration;
    }
}
