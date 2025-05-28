using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SharpScheduler.Models
{
    public class User : INotifyPropertyChanged
    {
        private string name = string.Empty; private string email = string.Empty;
        private string learningGoals = string.Empty;
        private int weeklyGoal = 5; // Default weekly goal of 5 tasks
        private ObservableCollection<LearningGoal> goals = new();

        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }
        public string LearningGoals
        {
            get => learningGoals;
            set
            {
                learningGoals = value;
                OnPropertyChanged();
            }
        }

        public int WeeklyGoal
        {
            get => weeklyGoal;
            set
            {
                weeklyGoal = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<LearningGoal> Goals
        {
            get => goals;
            set
            {
                goals = value;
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