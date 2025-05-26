using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Runtime.CompilerServices;
using System.Linq;
using SharpScheduler.Models;

namespace SharpScheduler
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Observable collections for UI binding
        public ObservableCollection<LearningTask> WeeklyTasks { get; } = new();
        public ObservableCollection<LearningTask> AllTasks { get; } = new();

        // Selected task for editing
        private LearningTask? selectedTask;
        public LearningTask? SelectedTask
        {
            get => selectedTask;
            set
            {
                selectedTask = value;
                OnPropertyChanged();
            }
        }

        // User profile
        private User currentUser;
        public User CurrentUser
        {
            get => currentUser;
            set
            {
                currentUser = value;
                OnPropertyChanged();
            }
        }

        // Progress tracking
        public int CompletedTasksCount => AllTasks.Count(t => t.IsCompleted);
        public int PendingTasksCount => AllTasks.Count(t => !t.IsCompleted);
        
        private double completionPercentage;
        public double CompletionPercentage
        {
            get => AllTasks.Any() ? (double)CompletedTasksCount / AllTasks.Count * 100 : 0;
            private set { } // Private setter that does nothing, just to support TwoWay binding
        }

        public MainWindow()
        {
            InitializeComponent();
            currentUser = new User();
            DataContext = this;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var newTask = new LearningTask();
            AllTasks.Add(newTask);
            SelectedTask = newTask;
            UpdateWeeklyTasks();
        }

        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask == null) return;
            UpdateWeeklyTasks();
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
            OnPropertyChanged(nameof(CompletionPercentage));
        }

        private void UpdateWeeklyTasks()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            var endOfWeek = startOfWeek.AddDays(7);

            WeeklyTasks.Clear();
            foreach (var task in AllTasks.Where(t =>
                t.ScheduledDate >= startOfWeek && t.ScheduledDate < endOfWeek))
            {
                WeeklyTasks.Add(task);
            }
        }
    }
}