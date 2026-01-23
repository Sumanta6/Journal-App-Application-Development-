using Microsoft.EntityFrameworkCore;
using Journalix.Entities;

namespace Journalix.Data;

public class JournalDbContext : DbContext
{
    public DbSet<JournalEntry> JournalEntries { get; set; } = null!;

    public JournalDbContext(DbContextOptions<JournalDbContext> options)
        : base(options) { }
}

