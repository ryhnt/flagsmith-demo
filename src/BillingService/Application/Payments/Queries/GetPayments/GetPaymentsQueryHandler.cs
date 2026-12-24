using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Abstractions.Persistence;
using BillingService.Application.Payments.Queries;

namespace BillingService.Application.Payments.Queries.GetPayments;

public sealed class GetPaymentsQueryHandler(IPaymentQueryRepository queryRepository)
    : IQueryHandler<GetPaymentsQuery, IReadOnlyList<PaymentQueryModel>>
{
    public Task<IReadOnlyList<PaymentQueryModel>> HandleAsync(GetPaymentsQuery query, CancellationToken cancellationToken = default) =>
        queryRepository.GetLatestAsync(query.Count, cancellationToken);
}
