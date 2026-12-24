using OrderService.Application.Customers.Queries;

namespace OrderService.Application.Abstractions.Persistence;

public interface ICustomerQueryRepository
{
    Task<IReadOnlyList<CustomerQueryModel>> GetAllAsync(CancellationToken cancellationToken = default);
}
