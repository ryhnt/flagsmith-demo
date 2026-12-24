using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Services;

public sealed record PaymentTerms(PaymentProvider Provider, decimal CommissionRate);
