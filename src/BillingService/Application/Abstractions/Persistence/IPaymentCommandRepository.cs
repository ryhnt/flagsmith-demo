using BillingService.Domain.Payments;

namespace BillingService.Application.Abstractions.Persistence;

public interface IPaymentCommandRepository
{
    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
}
