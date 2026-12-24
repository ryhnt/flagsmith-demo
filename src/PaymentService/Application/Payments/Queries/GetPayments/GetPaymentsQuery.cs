using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Payments.Queries;

namespace PaymentService.Application.Payments.Queries.GetPayments;

public sealed record GetPaymentsQuery(int Count = 20) : IQuery<IReadOnlyList<PaymentQueryModel>>;
