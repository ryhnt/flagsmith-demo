using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Common;

namespace BillingService.Application.Payments.Commands.ProcessPayment;

public sealed record ProcessPaymentCommand(Guid OrderId, UserContext Customer, decimal Amount) : ICommand<ProcessPaymentCommandResult>;
