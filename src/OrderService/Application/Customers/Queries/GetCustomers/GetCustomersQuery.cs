using OrderService.Application.Abstractions.Messaging;

namespace OrderService.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : IQuery<IReadOnlyList<CustomerQueryModel>>;
