using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions.Persistence;
using OrderService.Application.Customers.Queries;

namespace OrderService.Infrastructure.Persistence;

public sealed class PostgresCustomerQueryRepository(IDbContextFactory<CommerceDbContext> dbContextFactory)
    : ICustomerQueryRepository
{
    public async Task<IReadOnlyList<CustomerQueryModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Customers.AsNoTracking().OrderBy(c => c.Id)
            .Select(c => new CustomerQueryModel(c.Id, c.Name, c.Plan)).ToListAsync(cancellationToken);
    }
}
