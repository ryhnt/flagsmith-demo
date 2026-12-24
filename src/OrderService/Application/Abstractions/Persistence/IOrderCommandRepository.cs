using OrderService.Domain.Orders;

namespace OrderService.Application.Abstractions.Persistence;

public interface IOrderCommandRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
}
