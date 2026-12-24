using OrderService.Application.Common;

namespace OrderService.Application.Abstractions.Payments;

// Ödeme servisine giden çağrılar. Handler'lar hangi servise (PaymentService / BillingService)
// gidildiğini bilmez; bu karar Infrastructure'daki PaymentServiceRouter'da flag ile verilir.
public interface IPaymentServiceClient
{
    Task<PaymentReceipt> ProcessPaymentAsync(Guid orderId, decimal amount, UserContext user, CancellationToken cancellationToken = default);

    Task<PaymentTerms> GetPaymentTermsAsync(UserContext user, CancellationToken cancellationToken = default);
}
