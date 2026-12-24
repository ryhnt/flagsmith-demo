using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Queries;

// Query model: listeleme için düzleştirilmiş görünüm. Sadece query store'da tutulur, projection ile dolar.
public sealed record OrderQueryModel(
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
    DateTime PlacedAt);
