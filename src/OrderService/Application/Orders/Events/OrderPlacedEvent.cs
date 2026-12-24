using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Events;

public sealed record OrderPlacedEvent(
    Guid OrderId,
    string CustomerId,
    string CustomerPlan,
    decimal Amount,
    decimal ShippingFee,
    decimal Total,
    CheckoutFlow CheckoutFlow,
    string PaymentServiceName,
    string PaymentProvider,
    decimal Commission,
    DateTime PlacedAt)
{
    public static OrderPlacedEvent From(Order order) => new(
        order.Id, order.CustomerId, order.CustomerPlan, order.Amount, order.ShippingFee, order.Total, order.CheckoutFlow,
        order.PaymentServiceName, order.PaymentProvider, order.Commission, order.PlacedAt);
}
