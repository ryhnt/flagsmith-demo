namespace OrderService.Application.Orders.Commands.PlaceOrder;

// Command sadece oluşan kaydın kimliğini döner; detaylar query side'dan okunur.
public sealed record PlaceOrderCommandResult(Guid OrderId);
