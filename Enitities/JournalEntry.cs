namespace Journalix.Entities;

public class JournalEntry
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string PrimaryMood { get; set; } = string.Empty;

    // MUST be string (DB storage)
    public string SecondaryMoods { get; set; } = string.Empty;

    // MUST be string (DB storage)
    public string Tags { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
