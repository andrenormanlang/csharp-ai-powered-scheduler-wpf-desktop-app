using System.Windows;
using SharpScheduler.Models;

namespace SharpScheduler.Views
{
    /// <summary>
    /// Interaction logic for TaskDetailsWindow.xaml
    /// </summary>
    public partial class TaskDetailsWindow : Window
    {
        public LearningTask Task { get; private set; }
        public bool IsDeleted { get; private set; }
        public bool SentToSuggestions { get; private set; }
        public bool IsFromSuggestion { get; private set; }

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

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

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

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}