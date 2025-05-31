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
    /// Modal dialog window for creating and editing learning suggestions in the SharpScheduler application.
    /// Demonstrates WPF dialog patterns, data binding with INotifyPropertyChanged, and form validation techniques.
    /// Educational focus: WPF window lifecycle, MVVM pattern implementation, and user input validation strategies.
    /// </summary>
    public partial class SuggestionDetailsWindow : Window, INotifyPropertyChanged
    {
        private SuggestionViewModel _viewModel;
        private string _originalSuggestionId;
        /// <summary>
        /// Gets the suggestion result from dialog interaction.
        /// Returns null if dialog was cancelled, otherwise contains the created/modified suggestion.
        /// </summary>
        public Suggestion? ResultSuggestion { get; private set; }

        /// <summary>
        /// Indicates whether this dialog is creating a new suggestion (true) or editing existing one (false).
        /// Used for UI state management and operation context.
        /// </summary>
        public bool IsNewSuggestion { get; private set; }

        /// <summary>
        /// Initializes a new suggestion details dialog window.
        /// Demonstrates WPF dialog initialization, data binding setup, and ComboBox population patterns.
        /// Educational focus: Constructor parameter patterns, conditional UI setup, and default value strategies.
        /// </summary>
        /// <param name="suggestion">Existing suggestion to edit, or null to create new suggestion</param>
        /// <param name="existingCategories">Collection of existing categories for ComboBox population</param>
        public SuggestionDetailsWindow(Suggestion? suggestion = null, IEnumerable<string>? existingCategories = null)
        {
            InitializeComponent();

            IsNewSuggestion = suggestion == null;

            if (suggestion != null)
            {
                // Store the original ID if editing an existing suggestion
                _originalSuggestionId = suggestion.Id;
            }
            else
            {
                _originalSuggestionId = Guid.Empty.ToString();
            }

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

        /// <summary>
        /// Creates a new suggestion instance with default values.
        /// Demonstrates object initialization patterns and GUID generation for unique identifiers.
        /// Uses target-typed new expressions (modern C# feature) and collection initialization.
        /// </summary>
        /// <returns>New suggestion with default property values</returns>
        private static Suggestion CreateNewSuggestion()
        {
            return new Suggestion
            {
                Id = Guid.NewGuid().ToString(),
                Title = "",
                Description = "",
                Category = "General",
                Level = TopicLevel.Intermediate,
                Priority = 5,
                Keywords = new List<string>(),
                Prerequisites = new List<string>(),
                EstimatedDuration = 2,
                IsActive = true
            };
        }

        /// <summary>
        /// Handles the save button click event to validate and save suggestion data.
        /// Demonstrates WPF event handling patterns, input validation, and dialog result management.
        /// Uses conditional logic for validation before closing dialog with positive result.
        /// </summary>
        /// <param name="sender">The save button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                // Get the base suggestion data from the view model
                var suggestionFromViewModel = _viewModel.ToSuggestion();

                // apply the correct ID based on whether it's a new or existing suggestion
                if (IsNewSuggestion)
                {
                    // For a new suggestion, the service's AddSuggestionAsync will generate the actual ID.
                    // We pass the suggestion without the ID from the VM, or let the record assign a temp one.
                    ResultSuggestion = suggestionFromViewModel;
                }
                else
                {
                    // For an existing suggestion, use its original ID
                    ResultSuggestion = suggestionFromViewModel with { Id = _originalSuggestionId };
                }

                DialogResult = true;
                Close();
            }
        }

        /// <summary>
        /// Handles the cancel button click event to close dialog without saving changes.
        /// Sets DialogResult to false to indicate cancellation to calling code.
        /// Demonstrates proper dialog cancellation patterns in WPF applications.
        /// </summary>
        /// <param name="sender">The cancel button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        /// <summary>
        /// Validates user input in the suggestion form using string validation and focus management.
        /// Demonstrates form validation patterns, early return strategies, and UI feedback mechanisms.
        /// Educational focus: Input validation best practices and user experience design.
        /// </summary>
        /// <returns>True if all required fields are valid, false otherwise</returns>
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

        /// <summary>
        /// Displays validation error message to user with UI visibility control.
        /// Demonstrates WPF visibility management and user feedback patterns.
        /// Used to provide immediate feedback for validation failures.
        /// </summary>
        /// <param name="message">Error message to display to the user</param>
        private void ShowValidationError(string message)
        {
            ValidationMessage.Text = message; ValidationMessage.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// INotifyPropertyChanged implementation event for data binding support.
        /// Enables automatic UI updates when properties change in the view model.
        /// Essential for WPF data binding and MVVM pattern implementation.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged event using CallerMemberName attribute for automatic property name resolution.
        /// Demonstrates modern C# attributes for reducing boilerplate code and improving maintainability.
        /// Educational focus: Compiler services and automatic parameter resolution.
        /// </summary>
        /// <param name="propertyName">Name of the property that changed (automatically provided by compiler)</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// ViewModel class for editing suggestions in the UI using MVVM pattern.
    /// Demonstrates data binding patterns, property change notification, and view-model separation.
    /// Educational focus: MVVM architecture, INotifyPropertyChanged implementation, and string manipulation.
    /// Features modern C# with nullable reference types and CallerMemberName attributes.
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
        private int _estimatedDuration = 2; private bool _isActive = true;

        /// <summary>
        /// Initializes a new SuggestionViewModel from an existing suggestion.
        /// Demonstrates object initialization patterns and string manipulation for UI presentation.
        /// Converts collection properties to comma-separated strings for text input fields.
        /// </summary>
        /// <param name="suggestion">Source suggestion to populate the view model</param>
        public SuggestionViewModel(Suggestion suggestion)
        {
            Title = suggestion.Title;
            Description = suggestion.Description;
            Category = suggestion.Category;
            Level = suggestion.Level;
            Priority = suggestion.Priority;
            KeywordsText = string.Join(", ", suggestion.Keywords);
            PrerequisitesText = string.Join(", ", suggestion.Prerequisites);
            EstimatedDuration = suggestion.EstimatedDuration; IsActive = suggestion.IsActive;
        }

        /// <summary>
        /// Gets or sets the suggestion title with automatic property change notification.
        /// Demonstrates standard MVVM property pattern with backing field and change notification.
        /// </summary>
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the suggestion description with property change notification.
        /// Supports multi-line text input for detailed learning task descriptions.
        /// </summary>
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the suggestion category for grouping and organization.
        /// Used with ComboBox for consistent categorization across the application.
        /// </summary>
        public string Category
        {
            get => _category;
            set
            {
                _category = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the topic difficulty level using the TopicLevel enumeration.
        /// Demonstrates enum data binding and selection in WPF applications.
        /// </summary>
        public TopicLevel Level
        {
            get => _level;
            set
            {
                _level = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the suggestion priority level (1-5 scale, where 1 is highest priority).
        /// Used for intelligent suggestion ranking and recommendation algorithms.
        /// </summary>
        public int Priority
        {
            get => _priority;
            set
            {
                _priority = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the comma-separated keywords text for UI display and editing.
        /// Demonstrates string-to-collection transformation patterns in view models.
        /// Converts between user-friendly string format and internal collection representation.
        /// </summary>
        public string KeywordsText
        {
            get => _keywordsText;
            set
            {
                _keywordsText = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the comma-separated prerequisites text for course dependency management.
        /// Enables prerequisite tracking and learning path construction.
        /// Supports flexible text input for complex dependency relationships.
        /// </summary>
        public string PrerequisitesText
        {
            get => _prerequisitesText;
            set
            {
                _prerequisitesText = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the estimated duration in hours for completing the learning task.
        /// Used for time management and schedule planning in the learning system.
        /// </summary>
        public int EstimatedDuration
        {
            get => _estimatedDuration;
            set
            {
                _estimatedDuration = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets whether the suggestion is active and available for selection.
        /// Controls suggestion visibility in the application interface.
        /// </summary>
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Converts the view model data back to a Suggestion record instance.
        /// Demonstrates string processing with LINQ, collection transformation, and object creation patterns.
        /// Educational focus: String.Split operations, LINQ filtering, and record type instantiation.
        /// Uses modern C# features like target-typed new expressions and collection initializers.
        /// </summary>
        /// <returns>New Suggestion instance populated from view model properties</returns>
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
                .ToList();

            return new Suggestion
            {
                Title = Title.Trim(),
                Description = Description.Trim(),
                Category = Category.Trim(),
                Level = Level,
                Priority = Priority,
                Keywords = keywords,
                Prerequisites = prerequisites,
                EstimatedDuration = EstimatedDuration,
                IsActive = true
            };
        }


        /// <summary>
        /// INotifyPropertyChanged implementation event for automatic UI synchronization.
        /// Essential for WPF data binding and real-time property change notifications.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged event using CallerMemberName attribute for automatic property name detection.
        /// Demonstrates modern C# compiler services and attribute-based parameter injection.
        /// Reduces boilerplate code and eliminates property name string literals.
        /// </summary>
        /// <param name="propertyName">Property name (automatically provided by CallerMemberName attribute)</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
