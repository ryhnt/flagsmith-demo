using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Orders.Events;
using OrderService.Application.Orders.Queries;
using OrderService.Infrastructure.Events;

namespace OrderService.Infrastructure.Projections;

// Write side'ın yayınladığı event'leri dinleyip query store'u günceller.
// Arka planda çalıştığı için query store kısa bir gecikmeyle güncellenir (eventual consistency).
public sealed class OrderQueryModelProjection(InMemoryEventBus eventBus, IOrderQueryRepository queryRepository)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var @event in eventBus.Reader.ReadAllAsync(stoppingToken))
        {
            if (@event is OrderPlacedEvent placed)
            {
                await queryRepository.UpsertAsync(new OrderQueryModel(
                    placed.OrderId, placed.CustomerId, placed.CustomerPlan, placed.Amount, placed.ShippingFee, placed.Total, placed.CheckoutFlow,
                    placed.PaymentServiceName, placed.PaymentProvider, placed.Commission, placed.PlacedAt), stoppingToken);
            }
        }
    }
}
