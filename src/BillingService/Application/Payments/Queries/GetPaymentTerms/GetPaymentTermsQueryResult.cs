using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Queries.GetPaymentTerms;

public sealed record GetPaymentTermsQueryResult(PaymentProvider Provider, decimal CommissionRate);
