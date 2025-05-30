namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents a summary of a week with task information for enhanced week navigation.
    /// Demonstrates computed properties, string interpolation, and data aggregation patterns.
    /// Used for displaying weekly progress statistics in the application interface.
    /// </summary>
    public class WeekSummary
    {
        /// <summary>
        /// Gets or sets the start date of the week (typically Monday).
        /// Used as the key identifier for week-based operations.
        /// </summary>
        public DateTime WeekStart { get; set; }

        /// <summary>
        /// Gets or sets the display-friendly week representation.
        /// Formatted string for UI presentation of the week period.
        /// </summary>
        public string WeekDisplay { get; set; } = "";

        /// <summary>
        /// Gets or sets the total number of tasks scheduled for this week.
        /// Used for progress calculation and display purposes.
        /// </summary>
        public int TaskCount { get; set; }

        /// <summary>
        /// Gets or sets the number of completed tasks in this week.
        /// Combined with TaskCount to calculate completion percentage.
        /// </summary>
        public int CompletedCount { get; set; }

        /// <summary>
        /// Gets or sets the completion percentage (0-100) for the week.
        /// Calculated value representing weekly progress achievement.
        /// </summary>
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets a textual summary of tasks for the week.
        /// Provides quick overview of week's learning activities.
        /// </summary>
        public string TaskSummary { get; set; } = "";

        /// <summary>
        /// Gets or sets the collection of task titles for detailed week view.
        /// Used for displaying specific tasks when expanding week information.
        /// </summary>
        public List<string> TaskTitles { get; set; } = new();

        /// <summary>
        /// Gets a formatted display string for task count with proper pluralization.
        /// Demonstrates computed property with conditional string formatting.
        /// </summary>
        public string TaskCountDisplay => $"{TaskCount} task{(TaskCount != 1 ? "s" : "")}";

        /// <summary>
        /// Gets a formatted display string showing completion progress with percentage.
        /// Uses string interpolation and format specifiers for consistent data presentation.
        /// </summary>
        public string CompletionDisplay => $"{CompletedCount}/{TaskCount} completed ({CompletionPercentage:F0}%)";
    }
}
