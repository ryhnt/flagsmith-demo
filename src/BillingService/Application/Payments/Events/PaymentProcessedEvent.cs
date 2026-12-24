using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Events;

public sealed record PaymentProcessedEvent(
    Guid PaymentId,
    Guid OrderId,
    string CustomerId,
    decimal Amount,
    PaymentProvider Provider,
    decimal Commission,
    DateTime ProcessedAt)
{
    public static PaymentProcessedEvent From(Payment payment) => new(
        payment.Id, payment.OrderId, payment.CustomerId, payment.Amount,
        payment.Provider, payment.Commission, payment.ProcessedAt);
}
