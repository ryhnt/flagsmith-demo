using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Common;

namespace PaymentService.Application.Payments.Queries.GetPaymentTerms;

// Ödeme yapmadan, bu müşteri için hangi sağlayıcı ve komisyonun uygulanacağını döndürür.
public sealed record GetPaymentTermsQuery(UserContext Customer) : IQuery<GetPaymentTermsQueryResult>;
