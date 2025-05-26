using System;
using System.ComponentModel;

namespace SharpScheduler.Models
{
    public record LearningTask : INotifyPropertyChanged
    {
        private bool isCompleted;

        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public DateTime ScheduledDate { get; init; }
        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
            }
        }
        public TopicLevel Level { get; init; }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public enum TopicLevel
    {
        Intermediate,
        Advanced
    }
}