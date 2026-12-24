using OrderService.Application.Abstractions.Events;
using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Abstractions.Payments;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Orders.Events;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Commands.PlaceOrder;

public sealed class PlaceOrderCommandHandler(
    IFeatureFlagService featureFlags,
    IPaymentServiceClient paymentService,
    IOrderCommandRepository commandRepository,
    IEventBus eventBus)
    : ICommandHandler<PlaceOrderCommand, PlaceOrderCommandResult>
{
    public async Task<PlaceOrderCommandResult> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        // Koşul tek yerde: hangi checkout akışının kullanılacağına burada karar verilir.
        var checkoutFlow = await featureFlags.IsEnabledAsync(FeatureFlagKeys.NewCheckout, command.Customer)
            ? CheckoutFlow.New
            : CheckoutFlow.Legacy;

        // Eski checkout'ta kargo ücreti eklenir, yenisinde kargo ücretsiz. Ödenen tutar buna göre değişir.
        var total = command.Amount + ShippingPolicy.FeeFor(checkoutFlow);

        var orderId = Guid.NewGuid();

        // Ödeme, ödeme servisinde bir command olarak işlenir. Hangi servise gidileceğine
        // (PaymentService / BillingService) router karar verir; sağlayıcı kararını o servis verir.
        var receipt = await paymentService.ProcessPaymentAsync(orderId, total, command.Customer, cancellationToken);

        var order = Order.Place(orderId, command.Customer.Id, command.Customer.Plan, command.Amount, checkoutFlow,
            receipt.PaymentId, receipt.PaymentServiceName, receipt.Provider, receipt.Commission, DateTime.UtcNow);

        await commandRepository.AddAsync(order, cancellationToken);
        await eventBus.PublishAsync(OrderPlacedEvent.From(order), cancellationToken);

        return new PlaceOrderCommandResult(order.Id);
    }
}
