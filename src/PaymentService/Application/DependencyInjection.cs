using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Payments.Commands.ProcessPayment;
using PaymentService.Application.Payments.Queries.GetPayments;
using PaymentService.Application.Payments.Queries.GetPaymentTerms;
using PaymentService.Application.Payments.Services;
using PaymentService.Application.Payments.Queries;

namespace PaymentService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PaymentTermsResolver>();

        // Commands (command side)
        services.AddScoped<ICommandHandler<ProcessPaymentCommand, ProcessPaymentCommandResult>, ProcessPaymentCommandHandler>();

        // Queries (query side)
        services.AddScoped<IQueryHandler<GetPaymentsQuery, IReadOnlyList<PaymentQueryModel>>, GetPaymentsQueryHandler>();
        services.AddScoped<IQueryHandler<GetPaymentTermsQuery, GetPaymentTermsQueryResult>, GetPaymentTermsQueryHandler>();

        return services;
    }
}
