using Microsoft.Extensions.Logging;
using BillingService.Application.Abstractions.Events;
using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Abstractions.Persistence;
using BillingService.Application.Payments.Events;
using BillingService.Application.Payments.Services;
using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Commands.ProcessPayment;

public sealed class ProcessPaymentCommandHandler(
    PaymentTermsResolver termsResolver,
    IPaymentCommandRepository commandRepository,
    IEventBus eventBus,
    ILogger<ProcessPaymentCommandHandler> logger)
    : ICommandHandler<ProcessPaymentCommand, ProcessPaymentCommandResult>
{
    public async Task<ProcessPaymentCommandResult> HandleAsync(ProcessPaymentCommand command, CancellationToken cancellationToken = default)
    {
        var terms = await termsResolver.ResolveAsync(command.Customer);

        // Gerçekte burada seçilen sağlayıcının (GlobalPay) API'si çağrılırdı.
        var payment = Payment.Process(command.OrderId, command.Customer.Id, command.Amount,
            terms.Provider, terms.CommissionRate, DateTime.UtcNow);

        logger.LogInformation("BillingService ödemeyi işledi: müşteri {CustomerId}, tutar {Amount}, sağlayıcı {Provider}, komisyon {Commission}",
            command.Customer.Id, command.Amount, payment.Provider, payment.Commission);

        await commandRepository.AddAsync(payment, cancellationToken);
        await eventBus.PublishAsync(PaymentProcessedEvent.From(payment), cancellationToken);

        return new ProcessPaymentCommandResult(payment.Id, payment.Provider, payment.CommissionRate, payment.Commission);
    }
}
