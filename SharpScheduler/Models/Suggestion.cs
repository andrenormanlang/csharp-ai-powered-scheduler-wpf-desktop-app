using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SharpScheduler.Models
{    /// <summary>
     /// Represents a learning topic suggestion with categorization and keywords
     /// Implements ISchedulable for shared scheduling behavior
     /// </summary>
    public record Suggestion : ISchedulable
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();

        // ISchedulable implementation with mutable properties
        private string _title = string.Empty;
        private string _description = string.Empty;
        private DateTime _scheduledDate = DateTime.Today;
        private bool _isCompleted = false;
        private TopicLevel _level = TopicLevel.Advanced; public string Title
        {
            get => _title;
            set => _title = value;
        }

        public string Description
        {
            get => _description;
            set => _description = value;
        }

        public DateTime ScheduledDate
        {
            get => _scheduledDate;
            set => _scheduledDate = value;
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set => _isCompleted = value;
        }

        public TopicLevel Level
        {
            get => _level;
            set => _level = value;
        }

        // Existing suggestion-specific properties
        public string Category { get; init; } = "General";
        public List<string> Keywords { get; init; } = new();
        public List<string> Prerequisites { get; init; } = new();
        public int Priority { get; init; } = 1; // 1-5 priority level (1=highest, 5=lowest)
        public int EstimatedDuration { get; init; } = 2; // Duration in hours
        public bool IsActive { get; init; } = true;
        public DateTime CreatedDate { get; init; } = DateTime.Now;        /// <summary>
                                                                          /// Gets a comma-separated display string of keywords for UI binding
                                                                          /// </summary>
        public string KeywordsDisplay => Keywords.Any() ? string.Join(", ", Keywords) : "None";

        /// <summary>
        /// Gets a user-friendly display string for priority level
        /// </summary>
        public string PriorityDisplay => Priority switch
        {
            1 => "🔴 Critical",
            2 => "🟠 High",
            3 => "🟡 Medium",
            4 => "🟢 Low",
            5 => "🔵 Optional",
            _ => $"Priority {Priority}"
        };

        public Suggestion() { }

        public Suggestion(string title, string description, string category = "General",
            List<string>? keywords = null, TopicLevel level = TopicLevel.Advanced, int priority = 1)
        {
            Title = title;
            Description = description;
            Category = category;
            Keywords = keywords ?? new List<string>();
            Level = level;
            Priority = priority;
        }

        /// <summary>
        /// Converts a Suggestion to a LearningTask for scheduling
        /// </summary>
        /// <param name="scheduledDate">The date to schedule the task</param>
        /// <returns>A new LearningTask based on this suggestion</returns>
        public LearningTask ToLearningTask(DateTime scheduledDate)
        {
            return new LearningTask(Title, Description, scheduledDate, Level);
        }

        /// <summary>
        /// Checks if this suggestion matches any of the provided keywords
        /// </summary>
        /// <param name="searchKeywords">Keywords to search for</param>
        /// <returns>True if any keyword matches</returns>
        public bool MatchesKeywords(params string[] searchKeywords)
        {
            if (searchKeywords == null || searchKeywords.Length == 0)
                return false;

            var allText = $"{Title} {Description} {Category} {string.Join(" ", Keywords)}";

            return searchKeywords.Any(keyword =>
                allText.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Schedule the suggestion for a specific date
        /// </summary>
        /// <param name="date">The date to schedule the suggestion</param>
        public void Schedule(DateTime date)
        {
            ScheduledDate = date;
        }

        /// <summary>
        /// Mark the suggestion as completed
        /// </summary>
        public void MarkCompleted()
        {
            IsCompleted = true;
        }

        /// <summary>
        /// Get a summary tuple of the suggestion's key information
        /// Demonstrates tuple return type usage
        /// </summary>
        /// <returns>A tuple containing title, scheduled date, and completion status</returns>
        public (string title, DateTime date, bool completed) GetSummary()
        {
            return (Title, ScheduledDate, IsCompleted);
        }
    }

    /// <summary>
    /// Container for suggestions data persistence
    /// </summary>
    public record SuggestionsData
    {
        public List<Suggestion> Suggestions { get; init; } = new();
        public DateTime LastUpdated { get; init; } = DateTime.Now;
        public string Version { get; init; } = "1.0";
    }
}
