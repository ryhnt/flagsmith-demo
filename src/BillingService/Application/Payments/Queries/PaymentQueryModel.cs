using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Queries;

// Query model: listeleme için düzleştirilmiş görünüm. Sadece query store'da tutulur, projection ile dolar.
public sealed record PaymentQueryModel(
    Guid PaymentId,
    Guid OrderId,
    string CustomerId,
    decimal Amount,
    PaymentProvider Provider,
    decimal Commission,
    DateTime ProcessedAt);
