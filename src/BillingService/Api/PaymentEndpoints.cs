using BillingService.Api.Contracts;
using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Payments.Commands.ProcessPayment;
using BillingService.Application.Payments.Queries.GetPayments;
using BillingService.Application.Payments.Queries.GetPaymentTerms;
using BillingService.Application.Payments.Queries;

namespace BillingService.Api;

public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var payments = app.MapGroup("/payments");

        // Command: ödeme al (command side)
        payments.MapPost("/", async (ProcessPaymentRequest body, HttpRequest request,
            ICommandHandler<ProcessPaymentCommand, ProcessPaymentCommandResult> handler, CancellationToken cancellationToken) =>
        {
            if (body.Amount <= 0)
                return Results.BadRequest("Amount must be greater than zero.");

            var result = await handler.HandleAsync(
                new ProcessPaymentCommand(body.OrderId, request.GetUserContext(), body.Amount), cancellationToken);
            return Results.Ok(result);
        });

        // Query: son ödemeler (query store)
        payments.MapGet("/", (IQueryHandler<GetPaymentsQuery, IReadOnlyList<PaymentQueryModel>> handler,
                CancellationToken cancellationToken) =>
            handler.HandleAsync(new GetPaymentsQuery(), cancellationToken));

        // Query: bu kullanıcıya uygulanacak sağlayıcı ve komisyon (ödeme yapmadan)
        payments.MapGet("/terms", (HttpRequest request, IQueryHandler<GetPaymentTermsQuery, GetPaymentTermsQueryResult> handler,
                CancellationToken cancellationToken) =>
            handler.HandleAsync(new GetPaymentTermsQuery(request.GetUserContext()), cancellationToken));

        return app;
    }
}
