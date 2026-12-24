using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Abstractions.Persistence;

public interface IOrderQueryRepository
{
    Task UpsertAsync(OrderQueryModel summary, CancellationToken cancellationToken = default);

    Task<OrderQueryModel?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderQueryModel>> GetLatestAsync(int count, CancellationToken cancellationToken = default);
}
