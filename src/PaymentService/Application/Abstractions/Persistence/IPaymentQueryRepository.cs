using PaymentService.Application.Payments.Queries;

namespace PaymentService.Application.Abstractions.Persistence;

public interface IPaymentQueryRepository
{
    Task UpsertAsync(PaymentQueryModel summary, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaymentQueryModel>> GetLatestAsync(int count, CancellationToken cancellationToken = default);
}
