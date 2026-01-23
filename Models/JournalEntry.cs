using SQLite;
using System;

namespace MyJournal.Models
{
    public class JournalEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        // Requirement: System-generated timestamps
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Requirement: Mood Tracking (Primary and Secondary)
        public string PrimaryMood { get; set; } = "Neutral";
        public string SecondaryMoods { get; set; } = string.Empty;

        // Requirement: Tagging system
        public string Tags { get; set; } = string.Empty;
    }
}