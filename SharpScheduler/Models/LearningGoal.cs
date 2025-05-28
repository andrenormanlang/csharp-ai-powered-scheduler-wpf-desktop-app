using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SharpScheduler.Models
{
    public class LearningGoal : INotifyPropertyChanged
    {
        private string title = string.Empty;
        private string description = string.Empty;
        private DateTime deadline = DateTime.Today.AddDays(30);
        private bool isCompleted;

        public string Title
        {
            get => title;
            set
            {
                title = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => description;
            set
            {
                description = value;
                OnPropertyChanged();
            }
        }

        public DateTime Deadline
        {
            get => deadline;
            set
            {
                deadline = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}