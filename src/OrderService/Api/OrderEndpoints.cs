using OrderService.Api.Contracts;
using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Common;
using OrderService.Application.Orders.Commands.PlaceOrder;
using OrderService.Application.Orders.Queries.GetCheckoutPreview;
using OrderService.Application.Orders.Queries.GetOrderById;
using OrderService.Application.Orders.Queries.GetOrders;
using OrderService.Application.Orders.Queries;

namespace OrderService.Api;

public static class OrderEndpoints
{
    private const string DefaultPlan = "standard";

    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/orders");

        // Command: sipariş ver (command side).
        // 202 Accepted: query store projection ile kısa süre sonra güncellenir.
        orders.MapPost("/", async (PlaceOrderRequest body,
            ICommandHandler<PlaceOrderCommand, PlaceOrderCommandResult> handler, CancellationToken cancellationToken) =>
        {
            if (body.Amount <= 0)
                return Results.BadRequest("Amount must be greater than zero.");

            var customer = new UserContext(body.CustomerId, body.CustomerPlan ?? DefaultPlan);
            var result = await handler.HandleAsync(new PlaceOrderCommand(customer, body.Amount), cancellationToken);
            return Results.Accepted($"/orders/{result.OrderId}", result);
        });

        // Query: son siparişler (query store)
        orders.MapGet("/", (IQueryHandler<GetOrdersQuery, IReadOnlyList<OrderQueryModel>> handler,
                CancellationToken cancellationToken) =>
            handler.HandleAsync(new GetOrdersQuery(), cancellationToken));

        // Query: tek sipariş (query store)
        orders.MapGet("/{orderId:guid}", async (Guid orderId,
                IQueryHandler<GetOrderByIdQuery, OrderQueryModel?> handler, CancellationToken cancellationToken) =>
            await handler.HandleAsync(new GetOrderByIdQuery(orderId), cancellationToken) is { } summary
                ? Results.Ok(summary)
                : Results.NotFound());

        var checkout = app.MapGroup("/checkout");

        // Query: müşteri şimdi sipariş verse hangi akıştan geçer (hiçbir şey yazmaz)
        checkout.MapGet("/preview", (string customerId, string? customerPlan,
                IQueryHandler<GetCheckoutPreviewQuery, GetCheckoutPreviewQueryResult> handler, CancellationToken cancellationToken) =>
            handler.HandleAsync(new GetCheckoutPreviewQuery(new UserContext(customerId, customerPlan ?? DefaultPlan)), cancellationToken));

        // Senkron flag kullanım örneği (eski MVC controller'ları için kalıp)
        checkout.MapGet("/preview/sync", (string customerId, string? customerPlan, IFeatureFlagService featureFlags) =>
            new
            {
                customerId,
                newCheckoutEnabled = featureFlags.IsEnabled(FeatureFlagKeys.NewCheckout,
                    new UserContext(customerId, customerPlan ?? DefaultPlan)),
            });

        return app;
    }
}
