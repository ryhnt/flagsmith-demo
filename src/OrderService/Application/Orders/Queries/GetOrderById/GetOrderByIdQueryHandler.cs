using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler(IOrderQueryRepository queryRepository)
    : IQueryHandler<GetOrderByIdQuery, OrderQueryModel?>
{
    public Task<OrderQueryModel?> HandleAsync(GetOrderByIdQuery query, CancellationToken cancellationToken = default) =>
        queryRepository.GetByIdAsync(query.OrderId, cancellationToken);
}
