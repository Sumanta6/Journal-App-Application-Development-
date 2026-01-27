namespace Journalix.Models;

public class PublicJournalDisplayModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Preview { get; set; } = string.Empty;
    
    // Author information for public display
    public string AuthorEmail { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string DateText { get; set; } = string.Empty;
    
    public string PrimaryMood { get; set; } = string.Empty;
    public string MoodEmoji { get; set; } = string.Empty;
    
    public string Category { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
}
