using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SharpScheduler.Models
{
    public record LearningTask : ISchedulable, INotifyPropertyChanged
    {
        private string title = string.Empty;
        private string description = string.Empty;
        private DateTime scheduledDate = DateTime.Today;
        private bool isCompleted;
        private TopicLevel level;

        // Default constructor needed for deserialization
        public LearningTask() { }

        public LearningTask(string title, string description, DateTime scheduledDate, TopicLevel level, bool isCompleted = false)
        {
            this.title = title;
            this.description = description;
            this.scheduledDate = scheduledDate;
            this.level = level;
            this.isCompleted = isCompleted;
        }

        public string Title
        {
            get => title;
            set
            {
                title = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
            }
        }

        public string Description
        {
            get => description;
            set
            {
                description = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Description)));
            }
        }
        public DateTime ScheduledDate
        {
            get => scheduledDate;
            set
            {
                scheduledDate = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScheduledDate)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanBeCompleted)));
            }
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
            }
        }

        public TopicLevel Level
        {
            get => level;
            set
            {
                level = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Level)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Determines if the task can be completed based on its scheduled date
        /// Tasks can only be completed on or after their scheduled date
        /// </summary>
        public bool CanBeCompleted => ScheduledDate.Date <= DateTime.Today;

        // ISchedulable implementation with unique ID
        public string Id { get; init; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Schedule the task for a specific date
        /// </summary>
        /// <param name="date">The date to schedule the task</param>
        public void Schedule(DateTime date)
        {
            ScheduledDate = date;
        }

        /// <summary>
        /// Mark the task as completed
        /// </summary>
        public void MarkCompleted()
        {
            IsCompleted = true;
        }

        /// <summary>
        /// Get a summary tuple of the task's key information
        /// Demonstrates tuple return type usage
        /// </summary>
        /// <returns>A tuple containing title, scheduled date, and completion status</returns>
        public (string title, DateTime date, bool completed) GetSummary()
        {
            return (Title, ScheduledDate, IsCompleted);
        }
    }
    public enum TopicLevel
    {
        Beginner = 0,
        Intermediate = 1,
        Advanced = 2,
        Expert = 3,
        Master = 4
    }
}