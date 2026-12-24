using PaymentService.Domain.Payments;

namespace PaymentService.Application.Payments.Services;

public sealed record PaymentTerms(PaymentProvider Provider, decimal CommissionRate);
