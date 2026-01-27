using Journalix.Entities;
public class JournalEntry
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string PrimaryMood { get; set; } = string.Empty;

    public string SecondaryMoods { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Visibility control (default: false = Private for user privacy)
    public bool IsPublic { get; set; } = false;

    // Pinning control (limit: max 2 per user)
    public bool IsPinned { get; set; } = false;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
