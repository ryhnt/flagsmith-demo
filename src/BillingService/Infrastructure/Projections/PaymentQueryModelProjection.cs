using BillingService.Application.Abstractions.Persistence;
using BillingService.Application.Payments.Events;
using BillingService.Application.Payments.Queries;
using BillingService.Infrastructure.Events;

namespace BillingService.Infrastructure.Projections;

// Write side'ın yayınladığı event'leri dinleyip query store'u günceller.
// Arka planda çalıştığı için query store kısa bir gecikmeyle güncellenir (eventual consistency).
public sealed class PaymentQueryModelProjection(InMemoryEventBus eventBus, IPaymentQueryRepository queryRepository)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var @event in eventBus.Reader.ReadAllAsync(stoppingToken))
        {
            if (@event is PaymentProcessedEvent processed)
            {
                await queryRepository.UpsertAsync(new PaymentQueryModel(
                    processed.PaymentId, processed.OrderId, processed.CustomerId, processed.Amount,
                    processed.Provider, processed.Commission, processed.ProcessedAt), stoppingToken);
            }
        }
    }
}
