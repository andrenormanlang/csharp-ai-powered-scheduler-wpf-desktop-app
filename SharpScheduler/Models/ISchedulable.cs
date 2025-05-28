using System;

namespace SharpScheduler.Models
{
    /// <summary>
    /// Interface for schedulable items that can be planned and tracked
    /// Demonstrates interface-based polymorphism and shared behavior
    /// </summary>
    public interface ISchedulable
    {
        /// <summary>
        /// Unique identifier for the schedulable item
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Title or name of the schedulable item
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Detailed description of the item
        /// </summary>
        string Description { get; set; }

        /// <summary>
        /// Date when the item is scheduled
        /// </summary>
        DateTime ScheduledDate { get; set; }

        /// <summary>
        /// Whether the item has been completed
        /// </summary>
        bool IsCompleted { get; set; }

        /// <summary>
        /// Difficulty or topic level
        /// </summary>
        TopicLevel Level { get; set; }

        /// <summary>
        /// Schedule the item for a specific date
        /// </summary>
        /// <param name="date">The date to schedule the item</param>
        void Schedule(DateTime date);

        /// <summary>
        /// Mark the item as completed
        /// </summary>
        void MarkCompleted();

        /// <summary>
        /// Get a summary of the schedulable item
        /// </summary>
        /// <returns>A tuple containing key information about the item</returns>
        (string title, DateTime date, bool completed) GetSummary();
    }
}
