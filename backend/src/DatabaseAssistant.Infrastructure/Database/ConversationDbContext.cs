using DatabaseAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatabaseAssistant.Infrastructure.Database;

public class ConversationDbContext : DbContext
{
    public ConversationDbContext(DbContextOptions<ConversationDbContext> options) : base(options) { }

    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationMessage> ConversationMessages => Set<ConversationMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conversation>(e =>
        {
            e.ToTable("Conversations", "chat");
            e.HasKey(c => c.Id);
            e.HasMany(c => c.Messages).WithOne(m => m.Conversation).HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ConversationMessage>(e =>
        {
            e.ToTable("ConversationMessages", "chat");
            e.HasKey(m => m.Id);
            e.Property(m => m.Role).HasConversion<byte>();
            e.HasIndex(m => new { m.ConversationId, m.SequenceNumber }).IsUnique();
        });
    }
}
