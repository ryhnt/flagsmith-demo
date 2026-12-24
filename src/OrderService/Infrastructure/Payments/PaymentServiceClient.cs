using System.Net.Http.Json;
using OrderService.Application.Abstractions.Payments;
using OrderService.Application.Common;

namespace OrderService.Infrastructure.Payments;

// Bir ödeme servisine (PaymentService ya da BillingService) giden HTTP çağrıları.
// İki servis aynı sözleşmeyi sunduğu için aynı istemci ikisi için de kullanılır.
// Kullanıcı bilgisi her çağrıda header ile taşınır, böylece karşı servis de aynı kullanıcı için aynı flag kararını verir.
public sealed class PaymentServiceClient(HttpClient httpClient, string serviceName) : IPaymentServiceClient
{
    public string ServiceName => serviceName;

    private const string UserIdHeader = "X-User-Id";
    private const string UserPlanHeader = "X-User-Plan";

    public async Task<PaymentReceipt> ProcessPaymentAsync(Guid orderId, decimal amount, UserContext user,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "payments")
        {
            Content = JsonContent.Create(new { orderId, amount }),
        };
        AddUserHeaders(request, user);

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var receipt = (await response.Content.ReadFromJsonAsync<PaymentReceipt>(cancellationToken))!;
        return receipt with { PaymentServiceName = serviceName };
    }

    public async Task<PaymentTerms> GetPaymentTermsAsync(UserContext user, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "payments/terms");
        AddUserHeaders(request, user);

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var terms = (await response.Content.ReadFromJsonAsync<PaymentTerms>(cancellationToken))!;
        return terms with { PaymentServiceName = serviceName };
    }

    private static void AddUserHeaders(HttpRequestMessage request, UserContext user)
    {
        request.Headers.Add(UserIdHeader, user.Id);
        request.Headers.Add(UserPlanHeader, user.Plan);
    }
}
