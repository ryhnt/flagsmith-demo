using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Common;

namespace BillingService.Application.Payments.Queries.GetPaymentTerms;

// Ödeme yapmadan, bu müşteri için hangi sağlayıcı ve komisyonun uygulanacağını döndürür.
public sealed record GetPaymentTermsQuery(UserContext Customer) : IQuery<GetPaymentTermsQueryResult>;
