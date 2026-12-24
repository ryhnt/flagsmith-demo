using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery(int Count = 10) : IQuery<IReadOnlyList<OrderQueryModel>>;
