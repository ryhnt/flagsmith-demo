using Microsoft.EntityFrameworkCore;

namespace OrderService.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    // Tablolar yoksa oluşturur ve 20 müşteriyi ekler. Demo için yeterli;
    // gerçek projede bunun yerine EF Core migration'ları kullanılır.
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        var dbContextFactory = app.Services.GetRequiredService<IDbContextFactory<CommerceDbContext>>();
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await db.Database.EnsureCreatedAsync();
    }
}
