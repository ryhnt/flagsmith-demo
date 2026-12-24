using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Customers.Queries;
using OrderService.Application.Customers.Queries.GetCustomers;
using OrderService.Application.Orders.Commands.PlaceOrder;
using OrderService.Application.Orders.Queries.GetCheckoutPreview;
using OrderService.Application.Orders.Queries.GetOrderById;
using OrderService.Application.Orders.Queries.GetOrders;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Commands (command side)
        services.AddScoped<ICommandHandler<PlaceOrderCommand, PlaceOrderCommandResult>, PlaceOrderCommandHandler>();

        // Queries (query side)
        services.AddScoped<IQueryHandler<GetOrdersQuery, IReadOnlyList<OrderQueryModel>>, GetOrdersQueryHandler>();
        services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderQueryModel?>, GetOrderByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetCheckoutPreviewQuery, GetCheckoutPreviewQueryResult>, GetCheckoutPreviewQueryHandler>();
        services.AddScoped<IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerQueryModel>>, GetCustomersQueryHandler>();

        return services;
    }
}
