using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Abstractions.Persistence;

namespace OrderService.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryHandler(ICustomerQueryRepository customerRepository)
    : IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerQueryModel>>
{
    public Task<IReadOnlyList<CustomerQueryModel>> HandleAsync(GetCustomersQuery query, CancellationToken cancellationToken = default) =>
        customerRepository.GetAllAsync(cancellationToken);
}
