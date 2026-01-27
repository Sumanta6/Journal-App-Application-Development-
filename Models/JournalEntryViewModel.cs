using System.ComponentModel.DataAnnotations;

namespace Journalix.Models;

public class JournalEntryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.Today;
    public string PrimaryMood { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }   
    public DateTime? UpdatedAt { get; set; }

    public string SecondaryMoods { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public bool IsPublic { get; set; } = false;
}
