namespace Journalix.Models;

public class JournalEntryDisplayModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Preview { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty; // 👈 ONLY DATE INFO
    public string MoodEmoji { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public bool IsPinned { get; set; }
}
