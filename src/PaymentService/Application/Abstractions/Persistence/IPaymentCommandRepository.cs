using PaymentService.Domain.Payments;

namespace PaymentService.Application.Abstractions.Persistence;

public interface IPaymentCommandRepository
{
    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
}
