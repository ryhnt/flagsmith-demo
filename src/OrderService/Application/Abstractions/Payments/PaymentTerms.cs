namespace OrderService.Application.Abstractions.Payments;

public sealed record PaymentTerms(string Provider, decimal CommissionRate, string PaymentServiceName = "");
