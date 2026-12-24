namespace OrderService.Domain.Orders;

// Kargo kuralı: eski checkout'ta sabit kargo ücreti alınır, yeni checkout'ta kargo ücretsizdir.
// Hangi checkout'un kullanılacağına order.new-checkout flag'i karar verir.
public static class ShippingPolicy
{
    public const decimal LegacyShippingFee = 30m;

    public static decimal FeeFor(CheckoutFlow checkoutFlow) =>
        checkoutFlow == CheckoutFlow.New ? 0m : LegacyShippingFee;
}
