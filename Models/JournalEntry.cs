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
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Moods 
        public string PrimaryMood { get; set; } = string.Empty;
        public string? SecondaryMood1 { get; set; }
        public string? SecondaryMood2 { get; set; }
        public string MoodCategory { get; set; } = "Neutral"; // Positive, Neutral, Negative

        public string Tags { get; set; } = string.Empty;

        public int WordCount => string.IsNullOrWhiteSpace(Content)
            ? 0 : Content.Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}