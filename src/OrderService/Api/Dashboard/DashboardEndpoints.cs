using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Common;
using OrderService.Application.Customers.Queries;
using OrderService.Application.Customers.Queries.GetCustomers;
using OrderService.Application.Orders.Queries.GetCheckoutPreview;

namespace OrderService.Api.Dashboard;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        // Veritabanındaki müşteriler ve her biri için şu anki flag kararları (hiçbir şey yazmaz).
        app.MapGet("/dashboard/customers", async (
            IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerQueryModel>> customersHandler,
            IQueryHandler<GetCheckoutPreviewQuery, GetCheckoutPreviewQueryResult> previewHandler,
            CancellationToken cancellationToken) =>
        {
            var customers = await customersHandler.HandleAsync(new GetCustomersQuery(), cancellationToken);

            return await Task.WhenAll(customers.Select(async customer =>
            {
                var preview = await previewHandler.HandleAsync(
                    new GetCheckoutPreviewQuery(new UserContext(customer.Id, customer.Plan)), cancellationToken);

                return new
                {
                    preview.CustomerId,
                    CustomerName = customer.Name,
                    preview.CustomerPlan,
                    preview.CheckoutFlow,
                    preview.ShippingFee,
                    preview.PaymentServiceName,
                    preview.PaymentProvider,
                    preview.CommissionRate,
                };
            }));
        });

        return app;
    }
}
