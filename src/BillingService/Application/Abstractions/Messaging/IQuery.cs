namespace BillingService.Application.Abstractions.Messaging;

// Query: sadece query store'dan okur, durumu değiştirmez (query side).
public interface IQuery<TResult>;
