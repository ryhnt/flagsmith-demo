using System.Collections.Concurrent;
using BillingService.Application.Abstractions.Persistence;
using BillingService.Domain.Payments;

namespace BillingService.Infrastructure.Persistence;

// Command store. Gerçekte ilişkisel veritabanı (ör. SQL Server) olur.
public sealed class InMemoryPaymentCommandRepository : IPaymentCommandRepository
{
    private readonly ConcurrentDictionary<Guid, Payment> _payments = new();

    public Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        _payments[payment.Id] = payment;
        return Task.CompletedTask;
    }
}
