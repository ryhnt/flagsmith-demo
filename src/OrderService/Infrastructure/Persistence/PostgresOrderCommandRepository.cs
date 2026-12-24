using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Domain.Orders;

namespace OrderService.Infrastructure.Persistence;

// Command store: orders tablosu.
public sealed class PostgresOrderCommandRepository(IDbContextFactory<CommerceDbContext> dbContextFactory)
    : IOrderCommandRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
    }
}
