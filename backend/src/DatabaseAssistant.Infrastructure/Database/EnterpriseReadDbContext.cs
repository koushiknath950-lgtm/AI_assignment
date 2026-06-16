using DatabaseAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatabaseAssistant.Infrastructure.Database;

public class EnterpriseReadDbContext : DbContext
{
    public EnterpriseReadDbContext(DbContextOptions<EnterpriseReadDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("Customers", "dbo");
            e.HasKey(c => c.Id);
            e.Property(c => c.Status).HasConversion<byte>();
            e.HasMany(c => c.Orders).WithOne(o => o.Customer).HasForeignKey(o => o.CustomerId);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("Orders", "dbo");
            e.HasKey(o => o.Id);
            e.Property(o => o.Status).HasConversion<byte>();
        });
    }
}
