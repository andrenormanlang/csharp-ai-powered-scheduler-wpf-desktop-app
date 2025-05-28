using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SharpScheduler.Models;

namespace SharpScheduler.Views
{
    /// <summary>
    /// Interaction logic for SuggestionDetailsWindow.xaml
    /// </summary>
    public partial class SuggestionDetailsWindow : Window, INotifyPropertyChanged
    {
        private SuggestionViewModel _viewModel;

        public Suggestion? ResultSuggestion { get; private set; }
        public bool IsNewSuggestion { get; private set; }

        public SuggestionDetailsWindow(Suggestion? suggestion = null, IEnumerable<string>? existingCategories = null)
        {
            InitializeComponent();

            IsNewSuggestion = suggestion == null;
            _viewModel = new SuggestionViewModel(suggestion ?? CreateNewSuggestion());

            DataContext = _viewModel;

            // Populate category combo box with existing categories
            if (existingCategories != null)
            {
                foreach (var category in existingCategories.OrderBy(c => c))
                {
                    CategoryComboBox.Items.Add(category);
                }
            }

            // Add some default categories if none exist
            if (!CategoryComboBox.Items.Cast<string>().Any())
            {
                CategoryComboBox.Items.Add("C# Fundamentals");
                CategoryComboBox.Items.Add("Advanced C#");
                CategoryComboBox.Items.Add("WPF/XAML");
                CategoryComboBox.Items.Add("Async Programming");
                CategoryComboBox.Items.Add("Data Structures");
                CategoryComboBox.Items.Add("Design Patterns");
                CategoryComboBox.Items.Add("Testing");
                CategoryComboBox.Items.Add("Performance");
            }
        }

        private static Suggestion CreateNewSuggestion()
        {
            return new Suggestion
            {
                Id = Guid.NewGuid().ToString(),
                Title = "",
                Description = "",
                Category = "",
                Level = TopicLevel.Intermediate,
                Priority = 5,
                Keywords = new List<string>(),
                Prerequisites = new List<string>(),
                EstimatedDuration = 2,
                IsActive = true
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                ResultSuggestion = _viewModel.ToSuggestion();
                DialogResult = true;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            ValidationMessage.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(_viewModel.Title))
            {
                ShowValidationError("Title is required.");
                TitleTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.Description))
            {
                ShowValidationError("Description is required.");
                DescriptionTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_viewModel.Category))
            {
                ShowValidationError("Category is required.");
                CategoryComboBox.Focus();
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message)
        {
            ValidationMessage.Text = message;
            ValidationMessage.Visibility = Visibility.Visible;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// ViewModel for editing suggestions in the UI
    /// </summary>
    public class SuggestionViewModel : INotifyPropertyChanged
    {
        private string _title = "";
        private string _description = "";
        private string _category = "";
        private TopicLevel _level = TopicLevel.Intermediate;
        private int _priority = 5;
        private string _keywordsText = "";
        private string _prerequisitesText = "";
        private int _estimatedDuration = 2;
        private bool _isActive = true;

        public SuggestionViewModel(Suggestion suggestion)
        {
            Title = suggestion.Title;
            Description = suggestion.Description;
            Category = suggestion.Category;
            Level = suggestion.Level;
            Priority = suggestion.Priority;
            KeywordsText = string.Join(", ", suggestion.Keywords);
            PrerequisitesText = string.Join(", ", suggestion.Prerequisites);
            EstimatedDuration = suggestion.EstimatedDuration;
            IsActive = suggestion.IsActive;
        }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                _category = value;
                OnPropertyChanged();
            }
        }

        public TopicLevel Level
        {
            get => _level;
            set
            {
                _level = value;
                OnPropertyChanged();
            }
        }

        public int Priority
        {
            get => _priority;
            set
            {
                _priority = value;
                OnPropertyChanged();
            }
        }

        public string KeywordsText
        {
            get => _keywordsText;
            set
            {
                _keywordsText = value;
                OnPropertyChanged();
            }
        }

        public string PrerequisitesText
        {
            get => _prerequisitesText;
            set
            {
                _prerequisitesText = value;
                OnPropertyChanged();
            }
        }

        public int EstimatedDuration
        {
            get => _estimatedDuration;
            set
            {
                _estimatedDuration = value;
                OnPropertyChanged();
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged();
            }
        }

        public Suggestion ToSuggestion()
        {
            var keywords = KeywordsText
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim())
                .Where(k => !string.IsNullOrEmpty(k))
                .ToList();

            var prerequisites = PrerequisitesText
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList(); return new Suggestion
                {
                    Id = Guid.NewGuid().ToString(), // Will be set by service if updating
                    Title = Title.Trim(),
                    Description = Description.Trim(),
                    Category = Category.Trim(),
                    Level = Level,
                    Priority = Priority,
                    Keywords = keywords,
                    Prerequisites = prerequisites,
                    EstimatedDuration = EstimatedDuration,
                    IsActive = true // Always active since we removed the confusing checkbox
                };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
