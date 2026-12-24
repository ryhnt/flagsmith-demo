using BillingService.Application.Payments.Queries;

namespace BillingService.Application.Abstractions.Persistence;

public interface IPaymentQueryRepository
{
    Task UpsertAsync(PaymentQueryModel summary, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaymentQueryModel>> GetLatestAsync(int count, CancellationToken cancellationToken = default);
}
