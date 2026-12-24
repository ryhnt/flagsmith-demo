using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Orders.Queries.GetOrders;

public sealed class GetOrdersQueryHandler(IOrderQueryRepository queryRepository)
    : IQueryHandler<GetOrdersQuery, IReadOnlyList<OrderQueryModel>>
{
    public Task<IReadOnlyList<OrderQueryModel>> HandleAsync(GetOrdersQuery query, CancellationToken cancellationToken = default) =>
        queryRepository.GetLatestAsync(query.Count, cancellationToken);
}
