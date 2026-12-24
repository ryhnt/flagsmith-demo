using PaymentService.Api.Contracts;
using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Payments.Commands.ProcessPayment;
using PaymentService.Application.Payments.Queries.GetPayments;
using PaymentService.Application.Payments.Queries.GetPaymentTerms;
using PaymentService.Application.Payments.Queries;

namespace PaymentService.Api;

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
