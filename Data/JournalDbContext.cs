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
        // Create database if it doesn't exist
        Database.EnsureCreated();
        
        // Apply manual migrations for schema updates
        ApplyManualMigrations();
    }

    private void ApplyManualMigrations()
    {
        try
        {
            var connection = Database.GetDbConnection();
            connection.Open();

            // Check if IsPublic column exists
            using var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = @"
                SELECT COUNT(*) 
                FROM pragma_table_info('JournalEntries') 
                WHERE name='IsPublic'";

            var columnExists = (long)checkCommand.ExecuteScalar()! > 0;

            if (!columnExists)
            {
                // Add IsPublic column with default value 0 (false)
                using var alterCommand = connection.CreateCommand();
                alterCommand.CommandText = @"
                    ALTER TABLE JournalEntries 
                    ADD COLUMN IsPublic INTEGER NOT NULL DEFAULT 0";
                alterCommand.ExecuteNonQuery();

                Console.WriteLine("✅ Database migrated: Added IsPublic column");
            }

            // Check if UpdatedAt column exists
            using var checkUpdateCommand = connection.CreateCommand();
            checkUpdateCommand.CommandText = @"
                SELECT COUNT(*) 
                FROM pragma_table_info('JournalEntries') 
                WHERE name='UpdatedAt'";

            var updateColumnExists = (long)checkUpdateCommand.ExecuteScalar()! > 0;

            if (!updateColumnExists)
            {
                // Add UpdatedAt column (nullable)
                using var alterUpdateCommand = connection.CreateCommand();
                alterUpdateCommand.CommandText = @"
                    ALTER TABLE JournalEntries 
                    ADD COLUMN UpdatedAt DATETIME NULL";
                alterUpdateCommand.ExecuteNonQuery();

                Console.WriteLine("✅ Database migrated: Added UpdatedAt column");
            }

            // Check if IsPinned column exists
            using var checkPinnedCommand = connection.CreateCommand();
            checkPinnedCommand.CommandText = @"
                SELECT COUNT(*) 
                FROM pragma_table_info('JournalEntries') 
                WHERE name='IsPinned'";

            var pinnedColumnExists = (long)checkPinnedCommand.ExecuteScalar()! > 0;

            if (!pinnedColumnExists)
            {
                // Add IsPinned column with default value 0 (false)
                using var alterPinnedCommand = connection.CreateCommand();
                alterPinnedCommand.CommandText = @"
                    ALTER TABLE JournalEntries 
                    ADD COLUMN IsPinned INTEGER NOT NULL DEFAULT 0";
                alterPinnedCommand.ExecuteNonQuery();

                Console.WriteLine("✅ Database migrated: Added IsPinned column");
            }

            // Check if AutoLockMinutes column exists in Users table
            using var checkLockCommand = connection.CreateCommand();
            checkLockCommand.CommandText = @"
                SELECT COUNT(*) 
                FROM pragma_table_info('Users') 
                WHERE name='AutoLockMinutes'";

            var lockColumnExists = (long)checkLockCommand.ExecuteScalar()! > 0;

            if (!lockColumnExists)
            {
                // Add AutoLockMinutes column with default value 0 (Never)
                using var alterLockCommand = connection.CreateCommand();
                alterLockCommand.CommandText = @"
                    ALTER TABLE Users 
                    ADD COLUMN AutoLockMinutes INTEGER NOT NULL DEFAULT 0";
                alterLockCommand.ExecuteNonQuery();

                Console.WriteLine("✅ Database migrated: Added AutoLockMinutes column to Users");
            }

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Migration error: {ex.Message}");
            // Don't throw - let app continue with existing schema
        }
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
