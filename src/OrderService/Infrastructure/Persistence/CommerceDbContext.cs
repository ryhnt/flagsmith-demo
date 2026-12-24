using Microsoft.EntityFrameworkCore;
using OrderService.Application.Orders.Queries;
using OrderService.Domain.Customers;
using OrderService.Domain.Orders;

namespace OrderService.Infrastructure.Persistence;

// PostgreSQL (commerce-db container'ı, localhost:5433). Tablolar:
//   customers       → müşteriler (başlangıçta 20 müşteri eklenir, her 4. müşteri "pro")
//   orders          → command store: siparişin kendisi ve sipariş anındaki flag kararları
//   order_summaries → query store: listeleme için düzleştirilmiş görünüm, projection ile dolar
public sealed class CommerceDbContext(DbContextOptions<CommerceDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderQueryModel> OrderSummaries => Set<OrderQueryModel>();

    private static readonly string[] CustomerNames =
    [
        "Ayşe Yılmaz", "Mehmet Kaya", "Zeynep Demir", "Ali Çelik", "Elif Şahin",
        "Mustafa Yıldız", "Fatma Aydın", "Emre Öztürk", "Merve Arslan", "Burak Doğan",
        "Selin Kılıç", "Can Aslan", "Deniz Çetin", "Cem Koç", "Ece Kurt",
        "Oğuz Özdemir", "Buse Şimşek", "Kerem Polat", "İrem Erdoğan", "Arda Güneş",
    ];

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(customer =>
        {
            customer.ToTable("customers");
            customer.HasKey(c => c.Id);
            customer.HasData(CustomerNames.Select((name, i) =>
                new Customer($"customer-{i + 1:00}", name, (i + 1) % 4 == 0 ? "pro" : "standard")));
        });

        modelBuilder.Entity<Order>(order =>
        {
            order.ToTable("orders");
            order.HasKey(o => o.Id);
            order.HasOne<Customer>().WithMany().HasForeignKey(o => o.CustomerId);
            order.Property(o => o.CheckoutFlow).HasConversion<string>();
            order.Property(o => o.Amount).HasPrecision(12, 2);
            order.Property(o => o.ShippingFee).HasPrecision(12, 2);
            order.Property(o => o.Total).HasPrecision(12, 2);
            order.Property(o => o.Commission).HasPrecision(12, 2);
        });

        modelBuilder.Entity<OrderQueryModel>(summary =>
        {
            summary.ToTable("order_summaries");
            summary.HasKey(s => s.OrderId);
            summary.Property(s => s.CheckoutFlow).HasConversion<string>();
            summary.Property(s => s.Amount).HasPrecision(12, 2);
            summary.Property(s => s.ShippingFee).HasPrecision(12, 2);
            summary.Property(s => s.Total).HasPrecision(12, 2);
            summary.Property(s => s.Commission).HasPrecision(12, 2);
            summary.HasIndex(s => s.PlacedAt);
        });
    }
}
