namespace OrderService.Domain.Orders;

// Command model: iş kurallarını taşıyan entity. Sadece command store'da tutulur.
// Sipariş anındaki flag kararları (checkout akışı, ödeme servisi, ödeme sağlayıcısı) siparişle birlikte saklanır.
// Amount: ürün tutarı; ShippingFee: checkout akışına göre kargo; Total: ödenen tutar.
public sealed class Order
{
    public Guid Id { get; private set; }
    public string CustomerId { get; private set; }
    public string CustomerPlan { get; private set; }
    public decimal Amount { get; private set; }
    public decimal ShippingFee { get; private set; }
    public decimal Total { get; private set; }
    public CheckoutFlow CheckoutFlow { get; private set; }
    public Guid PaymentId { get; private set; }
    public string PaymentServiceName { get; private set; }
    public string PaymentProvider { get; private set; }
    public decimal Commission { get; private set; }
    public DateTime PlacedAt { get; private set; }

    private Order(Guid id, string customerId, string customerPlan, decimal amount, CheckoutFlow checkoutFlow,
        Guid paymentId, string paymentServiceName, string paymentProvider, decimal commission, DateTime placedAt)
    {
        Id = id;
        CustomerId = customerId;
        CustomerPlan = customerPlan;
        Amount = amount;
        CheckoutFlow = checkoutFlow;
        ShippingFee = ShippingPolicy.FeeFor(checkoutFlow);
        Total = amount + ShippingFee;
        PaymentId = paymentId;
        PaymentServiceName = paymentServiceName;
        PaymentProvider = paymentProvider;
        Commission = commission;
        PlacedAt = placedAt;
    }

    public static Order Place(Guid id, string customerId, string customerPlan, decimal amount, CheckoutFlow checkoutFlow,
        Guid paymentId, string paymentServiceName, string paymentProvider, decimal commission, DateTime placedAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new Order(id, customerId, customerPlan, amount, checkoutFlow, paymentId, paymentServiceName, paymentProvider, commission, placedAt);
    }
}
