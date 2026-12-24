using System.Collections.Concurrent;
using PaymentService.Application.Abstractions.Persistence;
using PaymentService.Application.Payments.Queries;

namespace PaymentService.Infrastructure.Persistence;

// Query store. Command store'dan tamamen ayrı; gerçekte okuma için optimize edilmiş ayrı bir veritabanı olur.
public sealed class InMemoryPaymentQueryRepository : IPaymentQueryRepository
{
    private readonly ConcurrentDictionary<Guid, PaymentQueryModel> _summaries = new();

    public Task UpsertAsync(PaymentQueryModel summary, CancellationToken cancellationToken = default)
    {
        _summaries[summary.PaymentId] = summary;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<PaymentQueryModel>> GetLatestAsync(int count, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<PaymentQueryModel>>(
            _summaries.Values.OrderByDescending(s => s.ProcessedAt).Take(count).ToList());
}
