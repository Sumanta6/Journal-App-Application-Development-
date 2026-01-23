using Microsoft.EntityFrameworkCore;
using Journalix.Models;

namespace Journalix.Data
{
    public class JournalDbContext : DbContext
    {
        public DbSet<JournalEntry> JournalEntries { get; set; }

        public JournalDbContext(DbContextOptions<JournalDbContext> options)
            : base(options)
        {
        }
    }
}
