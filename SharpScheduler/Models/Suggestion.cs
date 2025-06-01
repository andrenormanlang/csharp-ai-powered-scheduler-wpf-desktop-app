using System;
using System.Collections.Generic;
using System.ComponentModel; // Add this namespace
using System.Linq;
using System.Runtime.CompilerServices; // Add this namespace for [CallerMemberName]

namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents a learning topic suggestion with categorization and keywords
    /// Implements ISchedulable for shared scheduling behavior
    /// </summary>
    public record Suggestion : ISchedulable, INotifyPropertyChanged // Implement INotifyPropertyChanged
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();

        // ISchedulable implementation with mutable properties
        private string _title = string.Empty;
        private string _description = string.Empty;
        private DateTime _scheduledDate = DateTime.Today;
        private bool _isCompleted = false;
        private TopicLevel _level = TopicLevel.Advanced;

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value) // Only update if value actually changes
                {
                    _title = value;
                    OnPropertyChanged(); // Notify UI
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(); // Notify UI
                }
            }
        }

        public DateTime ScheduledDate
        {
            get => _scheduledDate;
            set
            {
                if (_scheduledDate != value)
                {
                    _scheduledDate = value;
                    OnPropertyChanged(); // Notify UI
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(); // Notify UI
                }
            }
        }

        public TopicLevel Level
        {
            get => _level;
            set
            {
                if (_level != value)
                {
                    _level = value;
                    OnPropertyChanged(); // Notify UI
                }
            }
        }

        // For `init` properties (like Category, Keywords, etc.), they can only be set during object construction.
        // If these values change, it implies that a *new* Suggestion record is being created (e.g., using 'with' expressions)
        // and replacing the old one in the collection, or the collection itself is reloaded.
        // Therefore, INotifyPropertyChanged is not typically implemented for `init` properties.
        public string Category { get; init; } = "General";
        public List<string> Keywords { get; init; } = new();
        public List<string> Prerequisites { get; init; } = new();
        public int Priority { get; init; } = 1; // 1-5 priority level (1=highest, 5=lowest)
        public int EstimatedDuration { get; init; } = 2; // Duration in hours
        public bool IsActive { get; init; } = true;
        public DateTime CreatedDate { get; init; } = DateTime.Now;

        /// <summary>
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
            // For init properties, assign directly in constructor
            Category = category;
            Keywords = keywords ?? new List<string>();
            Level = level;
            Priority = priority;
            // Other init properties will use their default initializers
        }

        /// <summary>
        /// Converts a Suggestion to a LearningTask for scheduling
        /// </summary>
        /// <param name="scheduledDate">The date to schedule the task</param>
        /// <returns>A new LearningTask based on this suggestion</returns>
        public LearningTask ToLearningTask(DateTime scheduledDate)
        {
            return new LearningTask(Title, Description, scheduledDate, Level,
                isCompleted: false, priority: Priority, estimatedDuration: EstimatedDuration,
                prerequisites: Prerequisites, keywords: Keywords);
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
            ScheduledDate = date; // This will now trigger OnPropertyChanged
        }

        /// <summary>
        /// Mark the suggestion as completed
        /// </summary>
        public void MarkCompleted()
        {
            IsCompleted = true; // This will now trigger OnPropertyChanged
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

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event to notify UI of property changes.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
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