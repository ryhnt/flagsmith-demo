namespace OrderService.Application.Abstractions.Payments;

// Ödeme servisinin sonucu. Sağlayıcı string tutulur: OrderService ödeme servislerinin enum'larına bağımlı değil.
// PaymentServiceName: ödemeyi hangi servisin işlediği (PaymentService / BillingService).
public sealed record PaymentReceipt(Guid PaymentId, string Provider, decimal CommissionRate, decimal Commission,
    string PaymentServiceName = "");
