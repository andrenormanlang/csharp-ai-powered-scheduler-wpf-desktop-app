namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents a summary of a week with task information for enhanced week navigation
    /// </summary>
    public class WeekSummary
    {
        public DateTime WeekStart { get; set; }
        public string WeekDisplay { get; set; } = "";
        public int TaskCount { get; set; }
        public int CompletedCount { get; set; }
        public double CompletionPercentage { get; set; }
        public string TaskSummary { get; set; } = "";
        public List<string> TaskTitles { get; set; } = new();
        public string TaskCountDisplay => $"{TaskCount} task{(TaskCount != 1 ? "s" : "")}";
        public string CompletionDisplay => $"{CompletedCount}/{TaskCount} completed ({CompletionPercentage:F0}%)";
    }
}
