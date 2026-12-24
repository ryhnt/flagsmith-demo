using PaymentService.Domain.Payments;

namespace PaymentService.Application.Payments.Commands.ProcessPayment;

public sealed record ProcessPaymentCommandResult(Guid PaymentId, PaymentProvider Provider, decimal CommissionRate, decimal Commission);
