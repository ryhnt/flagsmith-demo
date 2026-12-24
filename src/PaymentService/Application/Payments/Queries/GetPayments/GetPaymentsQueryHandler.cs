using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Abstractions.Persistence;
using PaymentService.Application.Payments.Queries;

namespace PaymentService.Application.Payments.Queries.GetPayments;

public sealed class GetPaymentsQueryHandler(IPaymentQueryRepository queryRepository)
    : IQueryHandler<GetPaymentsQuery, IReadOnlyList<PaymentQueryModel>>
{
    public Task<IReadOnlyList<PaymentQueryModel>> HandleAsync(GetPaymentsQuery query, CancellationToken cancellationToken = default) =>
        queryRepository.GetLatestAsync(query.Count, cancellationToken);
}
