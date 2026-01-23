using Journalix.Data;
using Journalix.Models;
using Microsoft.EntityFrameworkCore;

namespace Journalix.Services
{
    public class JournalService
    {
        private readonly JournalDbContext _db;

        public JournalService(JournalDbContext db)
        {
            _db = db;
            _db.Database.EnsureCreated();
        }

        // =========================
        // CREATE (one entry per day)
        // =========================
        public async Task<bool> SaveEntryAsync(JournalEntry entry)
        {
            var today = DateTime.Today;

            bool exists = await _db.JournalEntries
                .AnyAsync(e => e.CreatedAt.Date == today);

            if (exists)
                return false;

            entry.CreatedAt = DateTime.Now;

            _db.JournalEntries.Add(entry);
            await _db.SaveChangesAsync();

            return true;
        }

        // =========================
        // READ ALL (Entries page)
        // =========================
        public async Task<List<JournalEntry>> GetAllEntriesAsync()
        {
            return await _db.JournalEntries
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        // =========================
        // SEARCH + FILTER (Search page)
        // =========================
        public async Task<List<JournalEntry>> SearchEntriesAsync(
            string? searchText,
            DateTime? fromDate,
            DateTime? toDate,
            string? category,
            List<string> moods,
            List<string> tags)
        {
            var query = _db.JournalEntries.AsQueryable();

            // 🔍 Search title + content (HTML-safe)
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string text = searchText.ToLower();
                query = query.Where(e =>
                    e.Title.ToLower().Contains(text) ||
                    e.Content.ToLower().Contains(text)
                );
            }

            // 📅 Date range
            if (fromDate.HasValue)
                query = query.Where(e => e.CreatedAt.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(e => e.CreatedAt.Date <= toDate.Value.Date);

            // 📂 Category
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(e => e.Category == category);

            // 🙂 Primary mood
            if (moods.Any())
                query = query.Where(e => moods.Contains(e.PrimaryMood));

            // 🏷 Tags (comma-separated)
            if (tags.Any())
                query = query.Where(e =>
                    e.Tags != null &&
                    tags.Any(t => e.Tags.Contains(t))
                );

            return await query
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        // =========================
        // READ ONE (Edit)
        // =========================
        public async Task<JournalEntry?> GetEntryByIdAsync(int id)
        {
            return await _db.JournalEntries.FindAsync(id);
        }

        // =========================
        // UPDATE (Edit save)
        // =========================
        public async Task UpdateEntryAsync(JournalEntry entry)
        {
            _db.JournalEntries.Update(entry);
            await _db.SaveChangesAsync();
        }

        // =========================
        // DELETE
        // =========================
        public async Task DeleteEntryAsync(int id)
        {
            var entry = await _db.JournalEntries.FindAsync(id);
            if (entry == null)
                return;

            _db.JournalEntries.Remove(entry);
            await _db.SaveChangesAsync();
        }
    }
}
