using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Payments.Queries;

namespace BillingService.Application.Payments.Queries.GetPayments;

public sealed record GetPaymentsQuery(int Count = 20) : IQuery<IReadOnlyList<PaymentQueryModel>>;
