using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Queries.GetCheckoutPreview;

public sealed record GetCheckoutPreviewQueryResult(
    string CustomerId,
    string CustomerPlan,
    CheckoutFlow CheckoutFlow,
    decimal ShippingFee,
    string PaymentServiceName,
    string PaymentProvider,
    decimal CommissionRate);
