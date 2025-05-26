using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SharpScheduler.Models
{
    public record LearningTask : INotifyPropertyChanged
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
    }

    public enum TopicLevel
    {
        Intermediate,
        Advanced
    }
}