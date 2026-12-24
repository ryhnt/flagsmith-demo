using BillingService.Domain.Payments;

namespace BillingService.Application.Payments.Commands.ProcessPayment;

public sealed record ProcessPaymentCommandResult(Guid PaymentId, PaymentProvider Provider, decimal CommissionRate, decimal Commission);
