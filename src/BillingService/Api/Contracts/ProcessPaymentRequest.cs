namespace BillingService.Api.Contracts;

public sealed record ProcessPaymentRequest(Guid OrderId, decimal Amount);
