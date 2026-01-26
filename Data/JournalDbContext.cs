using Microsoft.EntityFrameworkCore;
using Journalix.Entities;

namespace Journalix.Data;

public class JournalDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<JournalEntry> JournalEntries { get; set; } = null!;

    public JournalDbContext(DbContextOptions<JournalDbContext> options)
        : base(options)
    {
        // ✅ THIS CREATES TABLES (CRITICAL)
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<JournalEntry>()
            .HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
