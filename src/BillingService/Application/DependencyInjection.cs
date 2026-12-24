using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Payments.Commands.ProcessPayment;
using BillingService.Application.Payments.Queries.GetPayments;
using BillingService.Application.Payments.Queries.GetPaymentTerms;
using BillingService.Application.Payments.Services;
using BillingService.Application.Payments.Queries;

namespace BillingService.Application;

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
