using System;
using System.Collections.Generic;

namespace Journalix.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }   // Primary Key

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        // Stored as date only (no time)
        public DateTime Date { get; set; }

        // Mood
        public string PrimaryMood { get; set; } = string.Empty;

        // Stored as comma-separated values (Happy,Excited)
        public string SecondaryMoods { get; set; } = string.Empty;

        // Tags: Health, Fitness, etc
        public string Tags { get; set; } = string.Empty;

        // Optional category
        public string Category { get; set; } = string.Empty;

        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
