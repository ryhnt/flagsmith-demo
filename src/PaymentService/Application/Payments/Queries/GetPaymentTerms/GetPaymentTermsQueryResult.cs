using PaymentService.Domain.Payments;

namespace PaymentService.Application.Payments.Queries.GetPaymentTerms;

public sealed record GetPaymentTermsQueryResult(PaymentProvider Provider, decimal CommissionRate);
