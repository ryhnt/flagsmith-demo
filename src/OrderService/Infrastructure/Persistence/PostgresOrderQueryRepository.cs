using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Orders.Queries;

namespace OrderService.Infrastructure.Persistence;

// Query store: order_summaries tablosu. Sadece projection yazar, sorgular buradan okur.
public sealed class PostgresOrderQueryRepository(IDbContextFactory<CommerceDbContext> dbContextFactory)
    : IOrderQueryRepository
{
    public async Task UpsertAsync(OrderQueryModel summary, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var existing = await db.OrderSummaries.FindAsync([summary.OrderId], cancellationToken);
        if (existing is null)
            db.OrderSummaries.Add(summary);
        else
            db.Entry(existing).CurrentValues.SetValues(summary);

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<OrderQueryModel?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.OrderSummaries.AsNoTracking().FirstOrDefaultAsync(s => s.OrderId == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderQueryModel>> GetLatestAsync(int count, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.OrderSummaries.AsNoTracking()
            .OrderByDescending(s => s.PlacedAt).Take(count).ToListAsync(cancellationToken);
    }
}
