using BillingService.Application.Common;
using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Services;

// Yeni serviste sağlayıcı ve komisyon sabit: flag yok.
// Hangi kullanıcının bu servise geleceğine OrderService'teki flag karar verir.
public sealed class PaymentTermsResolver
{
    private const decimal CommissionRate = 1.9m;

    public Task<PaymentTerms> ResolveAsync(UserContext user) =>
        Task.FromResult(new PaymentTerms(PaymentProvider.GlobalPay, CommissionRate));
}
