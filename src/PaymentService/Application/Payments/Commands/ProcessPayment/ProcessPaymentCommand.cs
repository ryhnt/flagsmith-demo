using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Application.Common;

namespace PaymentService.Application.Payments.Commands.ProcessPayment;

public sealed record ProcessPaymentCommand(Guid OrderId, UserContext Customer, decimal Amount) : ICommand<ProcessPaymentCommandResult>;
