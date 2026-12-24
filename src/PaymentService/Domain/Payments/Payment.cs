namespace PaymentService.Domain.Payments;

// Command model: iş kurallarını taşıyan entity. Sadece command store'da tutulur.
public sealed class Payment
{
    public Guid Id { get; }
    public Guid OrderId { get; }
    public string CustomerId { get; }
    public decimal Amount { get; }
    public PaymentProvider Provider { get; }
    public decimal CommissionRate { get; }
    public decimal Commission { get; }
    public DateTime ProcessedAt { get; }

    private Payment(Guid id, Guid orderId, string customerId, decimal amount,
        PaymentProvider provider, decimal commissionRate, DateTime processedAt)
    {
        Id = id;
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        Provider = provider;
        CommissionRate = commissionRate;
        Commission = Math.Round(amount * commissionRate / 100m, 2);
        ProcessedAt = processedAt;
    }

    public static Payment Process(Guid orderId, string customerId, decimal amount,
        PaymentProvider provider, decimal commissionRate, DateTime processedAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new Payment(Guid.NewGuid(), orderId, customerId, amount, provider, commissionRate, processedAt);
    }
}
