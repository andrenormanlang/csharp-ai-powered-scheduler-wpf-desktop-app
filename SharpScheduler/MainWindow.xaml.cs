using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using SharpScheduler.Models;
using SharpScheduler.Services;
using SharpScheduler.Views;

namespace SharpScheduler
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly DataService _dataService;
        private readonly SuggestionService _suggestionService;
        private DateTime _currentWeekStart;
        private ObservableCollection<LearningTask> _allTasks;
        private ObservableCollection<LearningTask> _suggestedTasks;
        private LearningTask? _selectedTask;
        private User _currentUser;
        private string _currentFile = string.Empty;

        // Suggestion Management Properties
        private ObservableCollection<Suggestion> _allSuggestions = new();
        private Suggestion? _selectedSuggestionItem;
        private string _searchText = "";
        private string _selectedCategory = "";
        private ObservableCollection<string> _availableCategories = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _dataService = new DataService();
            _suggestionService = new SuggestionService(_dataService);
            _currentWeekStart = GetStartOfWeek(DateTime.Today);
            _allTasks = new ObservableCollection<LearningTask>();
            _suggestedTasks = new ObservableCollection<LearningTask>();
            _currentUser = new User();
            LoadData();
            _ = RefreshSuggestionsAsync();
        }

        // Day Headers
        public string MondayHeader => _currentWeekStart.ToString("MMM dd");
        public string TuesdayHeader => _currentWeekStart.AddDays(1).ToString("MMM dd");
        public string WednesdayHeader => _currentWeekStart.AddDays(2).ToString("MMM dd");
        public string ThursdayHeader => _currentWeekStart.AddDays(3).ToString("MMM dd");
        public string FridayHeader => _currentWeekStart.AddDays(4).ToString("MMM dd");
        public string SaturdayHeader => _currentWeekStart.AddDays(5).ToString("MMM dd");
        public string SundayHeader => _currentWeekStart.AddDays(6).ToString("MMM dd");

        // Tasks by Day
        public ObservableCollection<LearningTask> MondayTasks => new(GetTasksForDay(_currentWeekStart));
        public ObservableCollection<LearningTask> TuesdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(1)));
        public ObservableCollection<LearningTask> WednesdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(2)));
        public ObservableCollection<LearningTask> ThursdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(3)));
        public ObservableCollection<LearningTask> FridayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(4)));
        public ObservableCollection<LearningTask> SaturdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(5)));
        public ObservableCollection<LearningTask> SundayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(6)));

        public string CurrentWeekDisplay => $"{_currentWeekStart:MMMM dd} - {_currentWeekStart.AddDays(6):MMMM dd, yyyy}";

        public ObservableCollection<LearningTask> AllTasks
        {
            get => _allTasks;
            set
            {
                _allTasks = value;
                OnPropertyChanged(nameof(AllTasks));
                UpdateAllDayProperties();
                UpdateStatistics();
                RefreshSuggestions(); // Update suggestions when tasks change
            }
        }

        public ObservableCollection<LearningTask> SuggestedTasks
        {
            get => _suggestedTasks;
            set
            {
                _suggestedTasks = value;
                OnPropertyChanged(nameof(SuggestedTasks));
            }
        }

        public LearningTask? SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged(nameof(SelectedTask));
            }
        }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        public double CompletionPercentage => AllTasks.Any()
            ? (double)AllTasks.Count(t => t.IsCompleted) / AllTasks.Count * 100
            : 0;

        public int CompletedTasksCount => AllTasks.Count(t => t.IsCompleted);
        public int PendingTasksCount => AllTasks.Count(t => !t.IsCompleted);

        // Suggestion Management Properties
        public ObservableCollection<Suggestion> AllSuggestions
        {
            get => _allSuggestions;
            set
            {
                _allSuggestions = value;
                OnPropertyChanged(nameof(AllSuggestions));
                UpdateSuggestionStatistics();
            }
        }

        public Suggestion? SelectedSuggestionItem
        {
            get => _selectedSuggestionItem;
            set
            {
                _selectedSuggestionItem = value;
                OnPropertyChanged(nameof(SelectedSuggestionItem));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
            }
        }

        public ObservableCollection<string> AvailableCategories
        {
            get => _availableCategories;
            set
            {
                _availableCategories = value;
                OnPropertyChanged(nameof(AvailableCategories));
            }
        }

        public int ActiveSuggestionsCount => AllSuggestions.Count(s => s.IsActive);

        private IEnumerable<LearningTask> GetTasksForDay(DateTime date)
        {
            return AllTasks.Where(t => t.ScheduledDate.Date == date.Date).OrderBy(t => t.Title);
        }

        private void UpdateAllDayProperties()
        {
            OnPropertyChanged(nameof(MondayTasks));
            OnPropertyChanged(nameof(TuesdayTasks));
            OnPropertyChanged(nameof(WednesdayTasks));
            OnPropertyChanged(nameof(ThursdayTasks));
            OnPropertyChanged(nameof(FridayTasks));
            OnPropertyChanged(nameof(SaturdayTasks));
            OnPropertyChanged(nameof(SundayTasks));

            OnPropertyChanged(nameof(MondayHeader));
            OnPropertyChanged(nameof(TuesdayHeader));
            OnPropertyChanged(nameof(WednesdayHeader));
            OnPropertyChanged(nameof(ThursdayHeader));
            OnPropertyChanged(nameof(FridayHeader));
            OnPropertyChanged(nameof(SaturdayHeader));
            OnPropertyChanged(nameof(SundayHeader));

            OnPropertyChanged(nameof(CurrentWeekDisplay));
            UpdateStatistics(); // Also update statistics when day properties change
        }

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(CompletionPercentage));
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
        }

        private void UpdateSuggestionStatistics()
        {
            OnPropertyChanged(nameof(ActiveSuggestionsCount));
            // Update available categories
            var categories = AllSuggestions.Select(s => s.Category).Distinct().OrderBy(c => c).ToList();
            categories.Insert(0, "All Categories");
            AvailableCategories = new ObservableCollection<string>(categories);
        }

        private async Task RefreshSuggestionsAsync()
        {
            try
            {
                if (AllSuggestions.Any())
                {
                    var suggestions = await _suggestionService.GetSuggestionsAsync(AllTasks.ToList());
                    SuggestedTasks = new ObservableCollection<LearningTask>(suggestions);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load suggestions: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void LoadData()
        {
            try
            {
                var data = await _dataService.LoadDataAsync(!string.IsNullOrEmpty(_currentFile) ? _currentFile : null);
                if (data.UserProfile != null)
                    CurrentUser = data.UserProfile;

                AllTasks = new ObservableCollection<LearningTask>(data.Tasks);

                // Only load suggestions if user has explicitly opened a file
                // For default app data (startup), start with empty suggestions list
                if (!string.IsNullOrEmpty(_currentFile))
                {
                    // User opened a specific file - load suggestions from it
                    AllSuggestions = new ObservableCollection<Suggestion>(data.Suggestions);
                }
                else
                {
                    // App startup with default data - start empty
                    AllSuggestions = new ObservableCollection<Suggestion>();
                }
            }
            catch (DataServiceException ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SaveData()
        {
            try
            {
                var data = new ApplicationData
                {
                    UserProfile = CurrentUser,
                    Tasks = AllTasks.ToList(),
                    Suggestions = AllSuggestions.ToList()
                };
                await _dataService.SaveDataAsync(data, !string.IsNullOrEmpty(_currentFile) ? _currentFile : null);
            }
            catch (DataServiceException ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private DateTime GetStartOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-1 * diff).Date;
        }

        private void PreviousWeek_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(-7);
            UpdateAllDayProperties();
        }

        private void NextWeek_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(7);
            UpdateAllDayProperties();
        }

        private void TaskItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is LearningTask task)
            {
                var detailsWindow = new TaskDetailsWindow(task);
                if (detailsWindow.ShowDialog() == true)
                {
                    if (detailsWindow.IsDeleted)
                    {
                        AllTasks.Remove(task);
                    }
                    SaveData();
                    UpdateAllDayProperties();
                }
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Create a new schedule? This will clear all current data.",
                "Confirm New", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                AllTasks.Clear();
                CurrentUser = new User();
                _currentFile = string.Empty;
                SaveData();
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                _currentFile = dialog.FileName;
                LoadData();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                _currentFile = dialog.FileName;
                SaveData();
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CreateSampleData_Click(object sender, RoutedEventArgs e)
        {
            // Instead of hardcoded sample tasks, we'll prompt to create an empty schedule
            if (MessageBox.Show("Create a new empty schedule?",
                "New Schedule", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                AllTasks.Clear();
                CurrentUser = new User();

                // Prompt to save the new empty schedule
                var dialog = new SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                    Title = "Save New Schedule",
                    FileName = "my_schedule.json"
                };

                if (dialog.ShowDialog() == true)
                {
                    _currentFile = dialog.FileName;
                    SaveData();
                    MessageBox.Show("New schedule created successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void LoadBasicSample_Click(object sender, RoutedEventArgs e)
        {
            // Instead of loading hardcoded samples, let the user select a JSON file
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Open Basic Sample JSON File"
            };

            if (dialog.ShowDialog() == true)
            {
                _currentFile = dialog.FileName;
                LoadData();
            }
        }

        private void LoadAdvancedSample_Click(object sender, RoutedEventArgs e)
        {
            // Instead of loading hardcoded samples, let the user select a JSON file
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Open Advanced Sample JSON File"
            };

            if (dialog.ShowDialog() == true)
            {
                _currentFile = dialog.FileName;
                LoadData();
            }
        }

        private void LoadSampleData_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Open Custom Sample JSON File"
            };

            if (dialog.ShowDialog() == true)
            {
                _currentFile = dialog.FileName;
                LoadData();
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sharp Scheduler - Learning Progress Tracker\nVersion 1.0\n\n" +
                "A tool to help you track your learning progress and schedule your study tasks.",
                "About Sharp Scheduler", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var task = new LearningTask("New Task", "", DateTime.Today, TopicLevel.Intermediate);
            var detailsWindow = new TaskDetailsWindow(task);

            if (detailsWindow.ShowDialog() == true && !detailsWindow.IsDeleted)
            {
                AllTasks.Add(task);
                SaveData();
            }
        }

        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            UpdateAllDayProperties();
            SaveData();
        }

        private void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
            MessageBox.Show("Profile saved successfully!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void RefreshSuggestions()
        {
            _ = RefreshSuggestionsAsync(); // Fire and forget for synchronous callers
        }

        private async void RefreshSuggestions_Click(object sender, RoutedEventArgs e)
        {
            await RefreshSuggestionsAsync();
        }

        private void AddSuggestedTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is LearningTask suggestedTask)
            {
                // Create a new task based on the suggestion with today's date
                var newTask = new LearningTask(
                    suggestedTask.Title,
                    suggestedTask.Description,
                    DateTime.Today,
                    suggestedTask.Level
                );

                var detailsWindow = new TaskDetailsWindow(newTask);
                if (detailsWindow.ShowDialog() == true && !detailsWindow.IsDeleted)
                {
                    AllTasks.Add(newTask);
                    SaveData();
                    RefreshSuggestions(); // Refresh suggestions after adding
                }
            }
        }

        // Suggestion Management Event Handlers
        private void SearchSuggestions_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Suggestion> filteredSuggestions;

                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    // No search text, use all suggestions
                    filteredSuggestions = AllSuggestions.ToList();
                }
                else
                {
                    // Search by keywords - simple text matching for now
                    var searchTerms = SearchText.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    filteredSuggestions = AllSuggestions.Where(s =>
                        searchTerms.Any(term =>
                            s.Title.ToLower().Contains(term) ||
                            s.Description.ToLower().Contains(term) ||
                            s.Keywords.Any(k => k.ToLower().Contains(term))
                        )).ToList();
                }

                // Apply category filter if specified
                var category = SelectedCategory == "All Categories" ? null : SelectedCategory;
                if (!string.IsNullOrEmpty(category))
                {
                    filteredSuggestions = filteredSuggestions
                        .Where(s => s.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                AllSuggestions = new ObservableCollection<Suggestion>(filteredSuggestions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to search suggestions: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void AddNewSuggestion_Click(object sender, RoutedEventArgs e)
        {
            var existingCategories = AllSuggestions.Select(s => s.Category).Distinct();
            var detailsWindow = new SuggestionDetailsWindow(null, existingCategories);

            if (detailsWindow.ShowDialog() == true && detailsWindow.ResultSuggestion != null)
            {
                try
                {
                    await _suggestionService.AddSuggestionAsync(detailsWindow.ResultSuggestion);
                    // Reload data to get the updated suggestions
                    LoadData();
                    MessageBox.Show("Suggestion added successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add suggestion: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void EditSuggestion_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSuggestionItem == null)
            {
                MessageBox.Show("Please select a suggestion to edit.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var existingCategories = AllSuggestions.Select(s => s.Category).Distinct();
            var detailsWindow = new SuggestionDetailsWindow(SelectedSuggestionItem, existingCategories);

            if (detailsWindow.ShowDialog() == true && detailsWindow.ResultSuggestion != null)
            {
                try
                {
                    await _suggestionService.UpdateSuggestionAsync(detailsWindow.ResultSuggestion.Id, detailsWindow.ResultSuggestion);
                    // Reload data to get the updated suggestions
                    LoadData();
                    MessageBox.Show("Suggestion updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update suggestion: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ToggleSuggestionStatus_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSuggestionItem == null)
            {
                MessageBox.Show("Please select a suggestion to toggle.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var updatedSuggestion = SelectedSuggestionItem with { IsActive = !SelectedSuggestionItem.IsActive };
                await _suggestionService.UpdateSuggestionAsync(updatedSuggestion.Id, updatedSuggestion);
                // Reload data to get the updated suggestions
                LoadData();
                MessageBox.Show($"Suggestion {(updatedSuggestion.IsActive ? "activated" : "deactivated")} successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to toggle suggestion status: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteSuggestion_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSuggestionItem == null)
            {
                MessageBox.Show("Please select a suggestion to delete.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete the suggestion '{SelectedSuggestionItem.Title}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _suggestionService.RemoveSuggestionAsync(SelectedSuggestionItem.Id);
                    // Reload data to get the updated suggestions
                    LoadData();
                    MessageBox.Show("Suggestion deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to delete suggestion: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ReloadSuggestionLibrary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Load suggestions from application data
                var suggestions = await _suggestionService.LoadSuggestionsAsync();
                AllSuggestions = new ObservableCollection<Suggestion>(suggestions);
                MessageBox.Show("Suggestions reloaded from user data!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to reload suggestions: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExportSuggestionLibrary_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Export Suggestions",
                FileName = "my_suggestions.json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _suggestionService.ExportSuggestionsAsync(dialog.FileName);
                    MessageBox.Show("Suggestions exported successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export suggestions: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ImportSuggestionLibrary_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Import Suggestions"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _suggestionService.ImportSuggestionsAsync(dialog.FileName);
                    // Reload data to get the imported suggestions
                    LoadData();
                    MessageBox.Show("Suggestions imported successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to import suggestions: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}