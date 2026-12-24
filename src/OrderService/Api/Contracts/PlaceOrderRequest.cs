namespace OrderService.Api.Contracts;

public sealed record PlaceOrderRequest(string CustomerId, string? CustomerPlan, decimal Amount);
