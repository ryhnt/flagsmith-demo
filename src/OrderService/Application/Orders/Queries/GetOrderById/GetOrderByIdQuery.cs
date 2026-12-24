using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid OrderId) : IQuery<OrderQueryModel?>;
