using System;
using System.Windows;
using SharpScheduler.Models;

namespace SharpScheduler.Views
{    /// <summary>
     /// Interaction logic for TaskDetailsWindow.xaml
     /// Provides a dialog for viewing and editing learning task details.
     /// Supports both new task creation and existing task modification.
     /// Educational focus: Demonstrates WPF dialog patterns, data context binding, conditional UI display,
     /// user confirmation dialogs, and modal window interaction patterns.
     /// </summary>
    public partial class TaskDetailsWindow : Window
    {
        /// <summary>
        /// The learning task being edited or viewed.
        /// </summary>
        public LearningTask Task { get; private set; }

        /// <summary>
        /// Indicates whether the user chose to delete the task.
        /// </summary>
        public bool IsDeleted { get; private set; }

        /// <summary>
        /// Indicates whether the user chose to send the task to suggestions.
        /// </summary>
        public bool SentToSuggestions { get; private set; }

        /// <summary>
        /// Indicates whether the user chose to duplicate the task.
        /// </summary>
        public bool IsDuplicated { get; private set; }

        /// <summary>
        /// The duplicated task if the user chose to duplicate.
        /// </summary>
        public LearningTask? DuplicatedTask { get; private set; }

        /// <summary>
        /// Indicates whether this task was created from a suggestion.
        /// Used to hide irrelevant UI controls for suggestion-derived tasks.
        /// </summary>
        public bool IsFromSuggestion { get; private set; }

        /// <summary>
        /// Initializes a new instance of the TaskDetailsWindow.
        /// </summary>
        /// <param name="task">The task to edit or view</param>
        /// <param name="isFromSuggestion">Whether this task originated from a suggestion</param>
        public TaskDetailsWindow(LearningTask task, bool isFromSuggestion = false)
        {
            InitializeComponent();
            Task = task;
            IsFromSuggestion = isFromSuggestion;
            DataContext = Task;

            // Hide irrelevant controls for tasks created from suggestions
            if (IsFromSuggestion)
            {
                CompletedCheckBox.Visibility = Visibility.Collapsed;
                SendToSuggestionsButton.Visibility = Visibility.Collapsed;
                Task.IsCompleted = false; // Ensure new task starts as not completed
            }
        }

        /// <summary>
        /// Handles the Save button click event.
        /// Sets DialogResult to true and closes the window.
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate that the scheduled date is not in the past
            if (Task.ScheduledDate.Date < DateTime.Today)
            {
                MessageBox.Show(
                    $"You cannot schedule a task for a past date.\n\n" +
                    $"Selected Date: {Task.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                    $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                    $"Please select today's date or a future date.",
                    "Past Date Not Allowed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Handles the Delete button click event.
        /// Shows confirmation dialog and marks task for deletion if confirmed.
        /// </summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete this task?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                IsDeleted = true;
                DialogResult = true;
                Close();
            }
        }

        /// <summary>
        /// Handles the Send to Suggestions button click event.
        /// Shows confirmation dialog and marks task to be sent to suggestions if confirmed.
        /// Allows users to convert completed tasks into reusable suggestions.
        /// </summary>
        private void SendToSuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Send this task to suggestions? This will help you plan similar learning topics in the future.",
                "Send to Suggestions", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SentToSuggestions = true;
                DialogResult = true;
                Close();
            }
        }

        /// <summary>
        /// Handles the Duplicate button click event.
        /// Creates a copy of the current task with a modified title and tomorrow's date.
        /// </summary>
        private void DuplicateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Create a duplicate task with new ID and modified properties
                DuplicatedTask = new LearningTask
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = Task.Title + " (Copy)",
                    Description = Task.Description,
                    ScheduledDate = Task.ScheduledDate.AddDays(1), // Schedule for next day
                    Level = Task.Level,
                    Priority = Task.Priority,
                    Keywords = Task.Keywords?.ToList() ?? new List<string>(),
                    Prerequisites = Task.Prerequisites?.ToList() ?? new List<string>(),
                    EstimatedDuration = Task.EstimatedDuration,
                    IsCompleted = false // New task should not be completed
                };

                IsDuplicated = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating duplicate task: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Cancel button click event.
        /// Closes the window without saving changes.
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}