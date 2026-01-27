using Journalix.Data;
using Journalix.Entities;
using Journalix.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace Journalix.Services;

public class JournalService
{
    private readonly JournalDbContext _db;
    private readonly AuthState _auth;

    public JournalService(JournalDbContext db, AuthState auth)
    {
        _db = db;
        _auth = auth;
        _db.Database.EnsureCreated();

    }

    public event Action? StreakChanged;

    // =========================
    // CREATE
    // =========================
    public async Task<bool> SaveEntryAsync(JournalEntryViewModel model)
    {
        var today = DateTime.Today;

        bool exists = await _db.JournalEntries
    .AnyAsync(e =>
        e.UserId == _auth.CurrentUserId &&
        e.CreatedAt.Date == today);

        if (exists)
            return false;

        var entity = new JournalEntry
        {
            Title = model.Title,
            Content = model.Content,
            Date = model.Date == default ? DateTime.Today : model.Date,
            PrimaryMood = model.PrimaryMood,
            SecondaryMoods = model.SecondaryMoods,
            Tags = model.Tags,
            Category = model.Category,
            IsPublic = model.IsPublic,
            CreatedAt = DateTime.Now,
            UserId = _auth.CurrentUserId!.Value
        };


        _db.JournalEntries.Add(entity);
        await _db.SaveChangesAsync();

        StreakChanged?.Invoke();
        return true;
    }

    // =========================
    // READ ALL (PREVIEW = PLAIN TEXT)
    // =========================
    public async Task<List<JournalEntryDisplayModel>> GetAllEntriesAsync()
    {
        return await _db.JournalEntries
            .AsNoTracking()
            .Where(e => e.UserId == _auth.CurrentUserId)
            .OrderByDescending(e => e.IsPinned)
            .ThenByDescending(e => e.CreatedAt)
            .Select(e => new JournalEntryDisplayModel
            {
                Id = e.Id,
                Title = e.Title,
                Preview = BuildPreview(e.Content),
                DateText = e.CreatedAt.ToString("MMM dd, yyyy"),
                MoodEmoji = e.PrimaryMood ?? "—",
                Category = e.Category,
                IsPublic = e.IsPublic,
                IsPinned = e.IsPinned
            })
            .ToListAsync();
    }
    private static string BuildPreview(string? html, int maxLength = 120)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        // 1. Remove HTML tags
        var text = System.Text.RegularExpressions.Regex
            .Replace(html, "<.*?>", string.Empty)
            .Trim();

        // 2. Limit length
        if (text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength) + "…";
    }


    // =========================
    // SEARCH + FILTER
    // =========================
    public async Task<List<JournalEntryDisplayModel>> SearchEntriesAsync(
        string? searchText,
        DateTime? fromDate,
        DateTime? toDate,
        string? category,
        List<string> moods,
        List<string> tags)
    {
        var query = _db.JournalEntries
            .AsNoTracking()
            .Where(e => e.UserId == _auth.CurrentUserId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(e =>
                e.Title.Contains(searchText) ||
                e.Content.Contains(searchText));

        if (fromDate.HasValue)
            query = query.Where(e => e.CreatedAt.Date >= fromDate.Value.Date);

        if (toDate.HasValue)
            query = query.Where(e => e.CreatedAt.Date <= toDate.Value.Date);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category == category);

        if (moods.Any())
            query = query.Where(e => e.PrimaryMood != null && moods.Contains(e.PrimaryMood));

        if (tags.Any())
            query = query.Where(e =>
                !string.IsNullOrWhiteSpace(e.Tags) &&
                tags.Any(t => e.Tags.Contains(t)));

        return await query
            .OrderByDescending(e => e.IsPinned)
            .ThenByDescending(e => e.CreatedAt)
            .Select(e => new JournalEntryDisplayModel
            {
                Id = e.Id,
                Title = e.Title,
                Preview = BuildPreview(e.Content),
                DateText = e.CreatedAt.ToString("MMM dd, yyyy"),
                MoodEmoji = e.PrimaryMood ?? "—",
                Category = e.Category,
                IsPinned = e.IsPinned
            })
            .ToListAsync();
    }

    // =========================
    // READ ONE (FULL HTML)
    // =========================
    public async Task<JournalEntryViewModel?> GetEntryByIdAsync(int id)
    {
        var entity = await _db.JournalEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.Id == id &&
                e.UserId == _auth.CurrentUserId);
        if (entity == null) return null;

        return new JournalEntryViewModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Content = entity.Content ?? "",
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            PrimaryMood = entity.PrimaryMood,
            SecondaryMoods = entity.SecondaryMoods,
            Tags = entity.Tags,
            Category = entity.Category,
            IsPublic = entity.IsPublic
        };
    }


    // =========================
    // UPDATE
    // =========================
    public async Task UpdateEntryAsync(JournalEntryViewModel model)
    {
        var entity = await _db.JournalEntries
            .FirstOrDefaultAsync(e =>
                e.Id == model.Id &&
                e.UserId == _auth.CurrentUserId);
        if (entity == null) return;

        entity.Title = model.Title;
        entity.Content = model.Content;
        entity.Date = model.Date;
        entity.PrimaryMood = model.PrimaryMood;
        entity.SecondaryMoods = model.SecondaryMoods;
        entity.Tags = model.Tags;
        entity.Category = model.Category;
        entity.IsPublic = model.IsPublic;
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        StreakChanged?.Invoke();
    }

    // =========================
    // DELETE
    // =========================
    public async Task DeleteEntryAsync(int id)
    {
        var entity = await _db.JournalEntries
            .FirstOrDefaultAsync(e =>
                e.Id == id &&
                e.UserId == _auth.CurrentUserId);
        if (entity == null) return;

        _db.JournalEntries.Remove(entity);
        await _db.SaveChangesAsync();

        StreakChanged?.Invoke();
    }

    // =========================
    // STREAK TRACKING
    // =========================
    public async Task<StreakStats> GetStreakStatsAsync()
    {
        var dates = await _db.JournalEntries
    .AsNoTracking()
    .Where(e => e.UserId == _auth.CurrentUserId)
    .Select(e => e.CreatedAt.Date)
    .Distinct()
    .OrderBy(d => d)
    .ToListAsync();


        if (!dates.Any()) return new StreakStats();

        int longest = 1, temp = 1;

        for (int i = 1; i < dates.Count; i++)
        {
            if ((dates[i] - dates[i - 1]).Days == 1)
            {
                temp++;
                longest = Math.Max(longest, temp);
            }
            else temp = 1;
        }

        int current = 1;
        var today = DateTime.Today;
        var last = dates.Last();

        if ((today - last).Days > 1)
            current = 0;
        else
        {
            for (int i = dates.Count - 1; i > 0; i--)
            {
                if ((dates[i] - dates[i - 1]).Days == 1) current++;
                else break;
            }
        }

        return new StreakStats
        {
            CurrentStreak = current,
            LongestStreak = longest,
            MissedDays = ((today - dates.First()).Days + 1) - dates.Count
        };
    }

    // =========================
    // ANALYTICS
    // =========================

    public async Task<string?> GetMostFrequentMoodAsync()
    {
        return await _db.JournalEntries
    .AsNoTracking()
    .Where(e => e.UserId == _auth.CurrentUserId)
            .Where(e => !string.IsNullOrWhiteSpace(e.PrimaryMood))
            .GroupBy(e => e.PrimaryMood!)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefaultAsync();
    }

    public async Task<List<MoodStat>> GetMoodDistributionAsync()
    {
        return await _db.JournalEntries
            .AsNoTracking()
            .Where(e => !string.IsNullOrWhiteSpace(e.PrimaryMood))
            .Where(e => e.UserId == _auth.CurrentUserId)
            .GroupBy(e => e.PrimaryMood!)
            .Select(g => new MoodStat
            {
                Mood = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(m => m.Count)
            .ToListAsync();
    }

    public async Task<List<string>> GetAllUserTagsAsync()
    {
        var entries = await _db.JournalEntries
            .AsNoTracking()
            .Where(e => e.UserId == _auth.CurrentUserId && !string.IsNullOrWhiteSpace(e.Tags))
            .Select(e => e.Tags!)
            .ToListAsync();

        return entries
            .SelectMany(tags => tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Distinct()
            .OrderBy(t => t)
            .ToList();
    }

    public async Task<List<TagStat>> GetTopTagsAsync()
    {
        var entries = await _db.JournalEntries
            .AsNoTracking()
            .Where(e => e.UserId == _auth.CurrentUserId && !string.IsNullOrWhiteSpace(e.Tags))
            .Select(e => e.Tags!)
            .ToListAsync();

        return entries
            .SelectMany(tags => tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .GroupBy(tag => tag)
            .Select(g => new TagStat
            {
                Tag = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(t => t.Count)
            .Take(5)
            .ToList();
    }

    public async Task<List<WritingStat>> GetWritingActivityAsync()
    {
        var data = await _db.JournalEntries
            .Where(e => e.UserId == _auth.CurrentUserId)
                    .AsNoTracking()
            .Where(e => !string.IsNullOrWhiteSpace(e.Content))
            .Select(e => new
            {
                Date = e.CreatedAt.Date,
                Content = e.Content!
            })
            .ToListAsync();

        return data
            .GroupBy(e => e.Date)
            .Select(g => new WritingStat
            {
                Date = g.Key,
                WordCount = g.Sum(e =>
                    e.Content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length)
            })
            .OrderBy(w => w.Date)
            .ToList();
    }

    // =========================
    // HELPERS
    // =========================
    private static string BuildPreview(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return "";

        var text = Regex.Replace(html, "<.*?>", string.Empty);
        return text.Length > 150 ? text.Substring(0, 150) + "…" : text;
    }
    // =========================
    // CALENDAR SUPPORT
    // =========================
    public async Task<Dictionary<DateTime, int>> GetEntryDatesAsync()
    {
        var entries = await _db.JournalEntries
            .AsNoTracking()
            .Where(e => e.UserId == _auth.CurrentUserId)
            .Select(e => new
            {
                Date = e.CreatedAt.Date,
                e.Id
            })
            .ToListAsync();

        return entries
            .GroupBy(e => e.Date)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(x => x.Id).First().Id
            );
    }
    // =========================
    // CALENDAR SUPPORT
    // =========================

    public async Task<Dictionary<DateTime, int>> GetEntryDatesForMonthAsync(int year, int month)
    {
        return await _db.JournalEntries
            .AsNoTracking()
.Where(e =>
    e.UserId == _auth.CurrentUserId &&
    e.CreatedAt.Year == year &&
    e.CreatedAt.Month == month)
            .GroupBy(e => e.CreatedAt.Date)
            .Select(g => new
            {
                Date = g.Key,
                EntryId = g.Max(e => e.Id)
            })
            .ToDictionaryAsync(x => x.Date, x => x.EntryId);
    }

    // =========================
    // PUBLIC JOURNALS
    // =========================
    public async Task<List<PublicJournalDisplayModel>> GetPublicEntriesAsync(
        string? tagFilter = null,
        int? authorFilter = null)
    {
        var query = _db.JournalEntries
            .AsNoTracking()
            .Include(e => e.User)
            .Where(e => e.IsPublic == true);  // SECURITY: Only public entries

        if (!string.IsNullOrWhiteSpace(tagFilter))
            query = query.Where(e => e.Tags.Contains(tagFilter));

        if (authorFilter.HasValue)
            query = query.Where(e => e.UserId == authorFilter.Value);

        return await query
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new PublicJournalDisplayModel
            {
                Id = e.Id,
                Title = e.Title,
                Content = e.Content,
                Preview = BuildPreview(e.Content),
                AuthorEmail = e.User.Email,
                AuthorId = e.UserId,
                CreatedAt = e.CreatedAt,
                DateText = e.CreatedAt.ToString("MMM dd, yyyy"),
                PrimaryMood = e.PrimaryMood,
                MoodEmoji = e.PrimaryMood ?? "—",
                Category = e.Category,
                Tags = e.Tags
            })
            .ToListAsync();
    }

    public async Task<bool> UpdateVisibilityAsync(int id, bool isPublic)
    {
        var entity = await _db.JournalEntries
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == _auth.CurrentUserId);

        if (entity == null) return false;

        entity.IsPublic = isPublic;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> UpdatePinStatusAsync(int id, bool isPinned)
    {
        var entity = await _db.JournalEntries
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == _auth.CurrentUserId);

        if (entity == null) return (false, "Entry not found.");

        if (isPinned)
        {
            // Check current pin count
            var pinCount = await _db.JournalEntries
                .CountAsync(e => e.UserId == _auth.CurrentUserId && e.IsPinned);

            if (pinCount >= 2)
            {
                return (false, "You can only pin up to 2 entries.");
            }
        }

        entity.IsPinned = isPinned;
        await _db.SaveChangesAsync();
        return (true, isPinned ? "Entry pinned successfully." : "Entry unpinned.");
    }
}
