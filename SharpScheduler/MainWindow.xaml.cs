using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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

        // Enhanced Week Navigation Properties
        private ObservableCollection<WeekSummary> _weeksWithTasks = new();
        private WeekSummary? _selectedWeekSummary;
        private string _weekSearchText = "";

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
                // Unsubscribe from old collection's PropertyChanged events
                if (_allTasks != null)
                {
                    UnsubscribeFromTaskEvents(_allTasks);
                    _allTasks.CollectionChanged -= AllTasks_CollectionChanged;
                }

                _allTasks = value;

                // Subscribe to new collection's PropertyChanged events
                if (_allTasks != null)
                {
                    SubscribeToTaskEvents(_allTasks);
                    _allTasks.CollectionChanged += AllTasks_CollectionChanged;
                }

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

        // Enhanced Progress Properties using tuples
        public string WeeklyProgressText
        {
            get
            {
                var (completed, total, percentage, _) = GetWeeklyProgress();
                return $"{completed} of {total} tasks scheduled this week completed ({(total > 0 ? (double)completed / total * 100 : 0):F1}%)";
            }
        }

        public double WeeklyProgressPercentage
        {
            get
            {
                var (completed, total, _, _) = GetWeeklyProgress();
                return total > 0 ? (double)completed / total * 100 : 0;
            }
        }

        public string WeeklyGoalStatus
        {
            get
            {
                var (completed, total, _, _) = GetWeeklyProgress();
                if (total == 0) return "📅 No tasks scheduled this week";

                var percentage = (double)completed / total * 100;
                return percentage >= 100 ? "🎯 Week Complete!" :
                       percentage >= 80 ? "🌟 Almost There!" :
                       percentage >= 50 ? "📈 Good Progress!" :
                       "💪 Keep Going!";
            }
        }

        public ObservableCollection<string> RecentAchievements
        {
            get
            {
                var recentCompleted = AllTasks
                    .Where(t => t.IsCompleted && t.ScheduledDate >= DateTime.Now.AddDays(-7))
                    .OrderByDescending(t => t.ScheduledDate)
                    .Take(5)
                    .Select(t => $"Completed '{t.Title}' on {t.ScheduledDate:MMM dd}")
                    .ToList();

                return new ObservableCollection<string>(recentCompleted.Any() ? recentCompleted : new[] { "No recent achievements - start completing tasks!" });
            }
        }

        /// <summary>
        /// Current learning streak: consecutive days with at least one completed task
        /// This motivates daily learning habits and consistency
        /// Purpose: Encourages users to maintain momentum in their learning journey
        /// </summary>
        public int CurrentStreak
        {
            get
            {
                var completedTasks = AllTasks
                    .Where(t => t.IsCompleted)
                    .OrderByDescending(t => t.ScheduledDate)
                    .ToList();

                if (!completedTasks.Any()) return 0;

                var streak = 0;
                var currentDate = DateTime.Today;

                // Check for consecutive days with completed tasks, starting from today and going backwards
                while (completedTasks.Any(t => t.ScheduledDate.Date == currentDate))
                {
                    streak++;
                    currentDate = currentDate.AddDays(-1);

                    // Prevent infinite loop by limiting to reasonable timeframe
                    if (streak > 365) break;
                }

                return streak;
            }
        }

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

        // Enhanced Week Navigation Properties
        public ObservableCollection<WeekSummary> WeeksWithTasks
        {
            get => _weeksWithTasks;
            set
            {
                _weeksWithTasks = value;
                OnPropertyChanged(nameof(WeeksWithTasks));
            }
        }

        public WeekSummary? SelectedWeekSummary
        {
            get => _selectedWeekSummary;
            set
            {
                _selectedWeekSummary = value;
                OnPropertyChanged(nameof(SelectedWeekSummary));
                if (value != null)
                {
                    NavigateToWeek(value.WeekStart);
                }
            }
        }

        public string WeekSearchText
        {
            get => _weekSearchText;
            set
            {
                _weekSearchText = value;
                OnPropertyChanged(nameof(WeekSearchText));
                FilterWeeksWithTasks();
            }
        }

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
            RefreshWeeksWithTasks(); // Refresh week navigation list
        }

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(CompletionPercentage));
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
            OnPropertyChanged(nameof(WeeklyProgressText));
            OnPropertyChanged(nameof(WeeklyProgressPercentage));
            OnPropertyChanged(nameof(WeeklyGoalStatus));
            OnPropertyChanged(nameof(RecentAchievements));
            OnPropertyChanged(nameof(CurrentStreak));
            UpdateTaskDistributionChart();
        }

        private void UpdateSuggestionStatistics()
        {
            // Update available categories
            var categories = AllSuggestions.Select(s => s.Category).Distinct().OrderBy(c => c).ToList();
            categories.Insert(0, "All Categories");
            AvailableCategories = new ObservableCollection<string>(categories);
        }

        #region Real-time Progress Updates

        /// <summary>
        /// Subscribe to PropertyChanged events for all tasks in the collection
        /// </summary>
        private void SubscribeToTaskEvents(IEnumerable<LearningTask> tasks)
        {
            foreach (var task in tasks)
            {
                task.PropertyChanged += Task_PropertyChanged;
            }
        }

        /// <summary>
        /// Unsubscribe from PropertyChanged events for all tasks in the collection
        /// </summary>
        private void UnsubscribeFromTaskEvents(IEnumerable<LearningTask> tasks)
        {
            foreach (var task in tasks)
            {
                task.PropertyChanged -= Task_PropertyChanged;
            }
        }

        /// <summary>
        /// Handle task property changes to trigger real-time progress updates
        /// </summary>
        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Update progress when IsCompleted or Level property changes
            if (e.PropertyName == nameof(LearningTask.IsCompleted) || e.PropertyName == nameof(LearningTask.Level))
            {
                // Update all progress-related properties immediately
                UpdateStatistics();
                OnPropertyChanged(nameof(TaskLevelDistribution)); // Explicitly update TaskLevelDistribution
                UpdateAllDayProperties();
                RefreshWeeksWithTasks();
            }
        }

        /// <summary>
        /// Handle collection changes to subscribe/unsubscribe from task events
        /// </summary>
        private void AllTasks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // Unsubscribe from removed items
            if (e.OldItems != null)
            {
                foreach (LearningTask task in e.OldItems)
                {
                    task.PropertyChanged -= Task_PropertyChanged;
                }
            }

            // Subscribe to new items
            if (e.NewItems != null)
            {
                foreach (LearningTask task in e.NewItems)
                {
                    task.PropertyChanged += Task_PropertyChanged;
                }
            }

            // Update progress when collection changes
            UpdateStatistics();
            OnPropertyChanged(nameof(TaskLevelDistribution)); // Explicitly update TaskLevelDistribution
            UpdateAllDayProperties();
            RefreshWeeksWithTasks();
        }

        #endregion

        #region Modern C# Features - Tuples and Custom Delegates

        /// <summary>
        /// Get comprehensive task statistics using tuple return type
        /// </summary>
        /// <returns>Tuple containing detailed statistics</returns>
        public (int completed, int pending, int total, double percentage, string mostCommonLevel) GetTaskStatistics()
        {
            var tasks = AllTasks.ToList();
            var completed = tasks.Count(t => t.IsCompleted);
            var pending = tasks.Count(t => !t.IsCompleted);
            var total = tasks.Count;
            var percentage = total > 0 ? (double)completed / total * 100 : 0;
            var mostCommonLevel = tasks.Any() ?
                tasks.GroupBy(t => t.Level)
                     .OrderByDescending(g => g.Count())
                     .First().Key.ToString() : "None";

            return (completed, pending, total, percentage, mostCommonLevel);
        }

        /// <summary>
        /// Get weekly progress summary using tuple return type
        /// </summary>
        /// <returns>Tuple containing weekly progress data</returns>
        public (int thisWeekCompleted, int thisWeekTotal, double weeklyGoalProgress, bool goalAchieved) GetWeeklyProgress()
        {
            var weekStart = _currentWeekStart;
            var weekEnd = weekStart.AddDays(7);

            var thisWeekTasks = AllTasks.Where(t => t.ScheduledDate >= weekStart && t.ScheduledDate < weekEnd).ToList();
            var completed = thisWeekTasks.Count(t => t.IsCompleted);
            var total = thisWeekTasks.Count;

            // Calculate progress based on actual weekly tasks scheduled, not the user's weekly goal
            var weeklyGoal = CurrentUser.WeeklyGoal;
            var goalProgress = weeklyGoal > 0 ? (double)completed / weeklyGoal * 100 : 0;
            var goalAchieved = total > 0 ? completed >= total : false; // Goal achieved when all scheduled tasks are completed

            return (completed, total, goalProgress, goalAchieved);
        }

        #endregion

        /// <summary>
        /// Update the task distribution chart with visual progress bars
        /// </summary>
        private void UpdateTaskDistributionChart()
        {
            OnPropertyChanged(nameof(TaskLevelDistribution));
        }

        /// <summary>
        /// Get task level distribution for visualization
        /// </summary>
        public ObservableCollection<LevelDistribution> TaskLevelDistribution
        {
            get
            {
                var total = AllTasks.Count;

                // Debug output
                System.Diagnostics.Debug.WriteLine($"TaskLevelDistribution called - Total tasks: {total}");

                // Create a dictionary of all possible levels with initial counts
                var allLevels = Enum.GetValues(typeof(TopicLevel))
                    .Cast<TopicLevel>()
                    .ToDictionary(l => l, _ => (total: 0, completed: 0));

                // Update counts for levels that have tasks
                foreach (var task in AllTasks)
                {
                    allLevels[task.Level] = (
                        allLevels[task.Level].total + 1,
                        allLevels[task.Level].completed + (task.IsCompleted ? 1 : 0)
                    );
                }

                // Convert to final result format with progression metrics
                var result = new ObservableCollection<LevelDistribution>();

                foreach (var kvp in allLevels.OrderBy(x => (int)x.Key))
                {
                    var levelTotal = kvp.Value.total;
                    var levelCompleted = kvp.Value.completed;
                    var completionRate = levelTotal > 0 ? (double)levelCompleted / levelTotal * 100 : 0;
                    var percentage = total > 0 ? (double)levelTotal / total * 100 : 0;

                    var levelData = new LevelDistribution
                    {
                        Level = GetLevelDisplayName(kvp.Key),
                        Count = levelTotal,
                        Percentage = percentage,
                        Completed = levelCompleted,
                        CompletionRate = completionRate
                    };

                    result.Add(levelData);

                    // Debug output for each level
                    System.Diagnostics.Debug.WriteLine($"Level {kvp.Key}: {levelTotal} tasks, {levelCompleted} completed ({completionRate:F1}%)");
                }

                System.Diagnostics.Debug.WriteLine($"Returning {result.Count} level entries");
                return result;
            }
        }

        /// <summary>
        /// Get a user-friendly display name for a TopicLevel
        /// </summary>
        private string GetLevelDisplayName(TopicLevel level)
        {
            return level switch
            {
                TopicLevel.Beginner => "Beginner (0)",
                TopicLevel.Intermediate => "Intermediate (1)",
                TopicLevel.Advanced => "Advanced (2)",
                TopicLevel.Expert => "Expert (3)",
                TopicLevel.Master => "Master (4)",
                _ => $"{level} ({(int)level})"
            };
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
                RefreshWeeksWithTasks(); // Initialize week search

                // Ensure all statistics and UI bindings are updated after loading data
                UpdateStatistics();
                UpdateAllDayProperties();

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

        private void Today_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = GetStartOfWeek(DateTime.Today);
            UpdateAllDayProperties();
        }

        // Enhanced Week Navigation Methods
        private void NavigateToWeek(DateTime weekStart)
        {
            _currentWeekStart = weekStart;
            UpdateAllDayProperties();
        }

        private void FilterWeeksWithTasks()
        {
            var filteredWeeks = GetAllWeeksWithTasks();

            if (!string.IsNullOrWhiteSpace(WeekSearchText))
            {
                var searchTerms = WeekSearchText.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                filteredWeeks = filteredWeeks.Where(w =>
                    searchTerms.Any(term =>
                        w.WeekDisplay.ToLower().Contains(term) ||
                        w.TaskTitles.Any(title => title.ToLower().Contains(term))
                    )).ToList();
            }

            WeeksWithTasks = new ObservableCollection<WeekSummary>(filteredWeeks);
        }

        private List<WeekSummary> GetAllWeeksWithTasks()
        {
            var weekSummaries = new List<WeekSummary>();

            if (!AllTasks.Any()) return weekSummaries;

            var tasksByWeek = AllTasks
                .GroupBy(t => GetStartOfWeek(t.ScheduledDate))
                .OrderBy(g => g.Key)
                .ToList();

            foreach (var weekGroup in tasksByWeek)
            {
                var weekStart = weekGroup.Key;
                var tasks = weekGroup.ToList();
                var completedTasks = tasks.Where(t => t.IsCompleted).ToList();

                var summary = new WeekSummary
                {
                    WeekStart = weekStart,
                    WeekDisplay = $"{weekStart:MMM dd} - {weekStart.AddDays(6):MMM dd, yyyy}",
                    TaskCount = tasks.Count,
                    CompletedCount = completedTasks.Count,
                    CompletionPercentage = tasks.Count > 0 ? (double)completedTasks.Count / tasks.Count * 100 : 0,
                    TaskTitles = tasks.Select(t => t.Title).ToList(),
                    TaskSummary = string.Join(", ", tasks.Take(3).Select(t => t.Title)) +
                                 (tasks.Count > 3 ? $", +{tasks.Count - 3} more" : "")
                };

                weekSummaries.Add(summary);
            }

            return weekSummaries;
        }

        private void RefreshWeeksWithTasks()
        {
            FilterWeeksWithTasks();
        }

        private async void TaskItem_Click(object sender, MouseButtonEventArgs e)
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
                    else if (detailsWindow.SentToSuggestions)
                    {
                        await HandleSendToSuggestions(task);
                    }
                    SaveData();
                    UpdateAllDayProperties();
                }
            }
        }

        /// <summary>
        /// Converts a LearningTask to a Suggestion and adds it to the suggestions collection
        /// </summary>
        private async Task HandleSendToSuggestions(LearningTask task)
        {
            try
            {
                // Convert LearningTask to Suggestion
                var suggestion = new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = task.Title,
                    Description = task.Description,
                    Category = "Completed Tasks", // Default category for tasks sent to suggestions
                    Level = task.Level,
                    Priority = 3, // Medium priority as default
                    Keywords = new List<string> { task.Level.ToString().ToLower() },
                    Prerequisites = new List<string>(),
                    EstimatedDuration = 2, // Default 2 hours
                    IsActive = true
                };

                // Add to suggestion service
                await _suggestionService.AddSuggestionAsync(suggestion);

                // Add to UI collection
                AllSuggestions.Add(suggestion);

                // Ask user if they want to remove the task from their schedule
                var result = MessageBox.Show(
                    $"Task '{task.Title}' has been converted to a suggestion!\n\nWould you like to remove it from your current schedule?",
                    "Task Converted to Suggestion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    AllTasks.Remove(task);
                }

                MessageBox.Show("Task successfully converted to suggestion!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to convert task to suggestion: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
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



        private void About_Click(object sender, RoutedEventArgs e)
        {
            // Test the TaskLevelDistribution property
            var distribution = TaskLevelDistribution;
            var message = $"Sharp Scheduler - Learning Progress Tracker\nVersion 1.0\n\n" +
                "A tool to help you track your learning progress and schedule your study tasks.\n\n" +
                $"Debug - Task Level Distribution:\n";

            foreach (var level in distribution)
            {
                message += $"• {level.Level}: {level.Count} tasks ({level.Percentage:F1}%) - {level.Completed} completed ({level.CompletionRate:F1}%)\n";
            }

            MessageBox.Show(message, "About Sharp Scheduler", MessageBoxButton.OK, MessageBoxImage.Information);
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
                // Create a new task based on the suggestion with user-selectable date
                var newTask = new LearningTask(
                    suggestedTask.Title,
                    suggestedTask.Description,
                    DateTime.Today, // This will be editable in the TaskDetailsWindow
                    suggestedTask.Level
                );

                var detailsWindow = new TaskDetailsWindow(newTask, isFromSuggestion: true);
                if (detailsWindow.ShowDialog() == true && !detailsWindow.IsDeleted)
                {
                    AllTasks.Add(newTask);

                    // Remove the suggestion from the SuggestedTasks list since it's now been converted to an active task
                    SuggestedTasks.Remove(suggestedTask);

                    SaveData();
                }
            }
        }

        // Suggestion Management Event Handlers
        private async void SearchSuggestions_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Always start by loading the full list of suggestions
                var allSuggestions = await _suggestionService.LoadSuggestionsAsync();
                var filteredSuggestions = new List<Suggestion>(allSuggestions);

                // Apply filters in sequence
                // 1. Filter by category first (if not "All Categories")
                if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != "All Categories")
                {
                    filteredSuggestions = filteredSuggestions
                        .Where(s => s.Category.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // 2. Then apply search text filter if present
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var searchTerms = SearchText.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    filteredSuggestions = filteredSuggestions
                        .Where(s => searchTerms.Any(term =>
                            s.Title.ToLower().Contains(term) ||
                            s.Description.ToLower().Contains(term) ||
                            s.Keywords.Any(k => k.ToLower().Contains(term))))
                        .ToList();
                }

                // 3. Sort the results by Title for consistency
                filteredSuggestions = filteredSuggestions.OrderBy(s => s.Title).ToList();

                // Update the UI collection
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
            Suggestion? suggestionToEdit = null;

            // Get the suggestion from the button's Tag or from SelectedSuggestionItem
            if (sender is Button button && button.Tag is Suggestion taggedSuggestion)
            {
                suggestionToEdit = taggedSuggestion;
            }
            else if (SelectedSuggestionItem != null)
            {
                suggestionToEdit = SelectedSuggestionItem;
            }

            if (suggestionToEdit == null)
            {
                MessageBox.Show("Please select a suggestion to edit.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var existingCategories = AllSuggestions.Select(s => s.Category).Distinct();
            var detailsWindow = new SuggestionDetailsWindow(suggestionToEdit, existingCategories);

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

        private void AddSuggestionToCalendar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Suggestion suggestion)
            {
                // Create a new task based on the suggestion with user-selectable date
                var newTask = new LearningTask(
                    suggestion.Title,
                    suggestion.Description,
                    DateTime.Today, // This will be editable in the TaskDetailsWindow
                    suggestion.Level
                );

                var detailsWindow = new TaskDetailsWindow(newTask, isFromSuggestion: true);
                if (detailsWindow.ShowDialog() == true && !detailsWindow.IsDeleted)
                {
                    AllTasks.Add(newTask);

                    // Remove the suggestion from both SuggestedTasks and AllSuggestions collections
                    var suggestedTask = SuggestedTasks.FirstOrDefault(st =>
                        st.Title == suggestion.Title && st.Description == suggestion.Description);
                    if (suggestedTask != null)
                    {
                        SuggestedTasks.Remove(suggestedTask);
                    }

                    // Remove from the suggestion management list
                    AllSuggestions.Remove(suggestion);

                    SaveData();
                    MessageBox.Show("Task added to calendar successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }



        private async void DeleteSuggestion_Click(object sender, RoutedEventArgs e)
        {
            Suggestion? suggestionToDelete = null;

            // Get the suggestion from the button's Tag or from SelectedSuggestionItem
            if (sender is Button button && button.Tag is Suggestion taggedSuggestion)
            {
                suggestionToDelete = taggedSuggestion;
            }
            else if (SelectedSuggestionItem != null)
            {
                suggestionToDelete = SelectedSuggestionItem;
            }

            if (suggestionToDelete == null)
            {
                MessageBox.Show("Please select a suggestion to delete.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete the suggestion '{suggestionToDelete.Title}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _suggestionService.RemoveSuggestionAsync(suggestionToDelete.Id);

                    // Remove from UI immediately and update statistics
                    AllSuggestions.Remove(suggestionToDelete);
                    if (SelectedSuggestionItem?.Id == suggestionToDelete.Id)
                    {
                        SelectedSuggestionItem = null;
                    }

                    // Also save the current data to ensure consistency
                    SaveData();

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

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask != null)
            {
                var result = MessageBox.Show($"Are you sure you want to delete the task '{SelectedTask.Title}'?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    AllTasks.Remove(SelectedTask);
                    SelectedTask = null;
                    SaveData();
                    UpdateAllDayProperties();
                }
            }
        }

        private async void SendTaskToSuggestions_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask != null)
            {
                var result = MessageBox.Show("Send this task to suggestions? This will help you plan similar learning topics in the future.",
                    "Send to Suggestions", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await HandleSendToSuggestions(SelectedTask);
                    SaveData();
                    UpdateAllDayProperties();
                }
            }
        }

        /// <summary>
        /// Example method demonstrating tuple deconstruction and modern C# features
        /// This shows practical usage of the modern C# features
        /// </summary>
        private async Task DemonstrateModernFeatures()
        {
            // Tuple deconstruction example
            var (completed, pending, total, percentage, mostCommonLevel) = GetTaskStatistics();
            var (weekCompleted, weekTotal, weekProgress, goalAchieved) = GetWeeklyProgress();

            // Demonstrate SuggestionService tuple methods
            var analytics = await _suggestionService.GetSuggestionAnalyticsAsync();
            var rankedSuggestions = await _suggestionService.GetRankedSuggestionsAsync(AllTasks.ToList());

            // Process suggestions with custom delegate
            var processingResult = await _suggestionService.ProcessSuggestionsAsync(suggestion =>
            {
                // Example processing logic
                if (string.IsNullOrEmpty(suggestion.Title))
                    return (false, "Title is required");

                if (suggestion.Priority < 1 || suggestion.Priority > 5)
                    return (false, "Invalid priority range");

                return (true, string.Empty);
            });

            // Example of using tuple returns in practical scenarios
            var summary = $"""
                Statistics Summary:
                - Total Tasks: {total} ({completed} completed, {pending} pending)
                - Weekly Progress: {weekCompleted}/{CurrentUser.WeeklyGoal} ({weekProgress:F1}%)
                - Most Common Level: {mostCommonLevel}
                - Current Streak: {CurrentStreak} days
                - Suggestions: {analytics.total} total, {analytics.active} active
                - Goal Status: {(goalAchieved ? "Achieved" : "In Progress")}
                """;

            // This demonstrates the power of tuples and async methods in real scenarios
        }

        private async void AnalyzeWithModernFeatures_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Show loading indicator
                Mouse.OverrideCursor = Cursors.Wait;

                // Demonstrate modern C# features
                await DemonstrateModernFeatures();

                // Get comprehensive analysis using tuples
                var (completed, pending, total, percentage, mostCommonLevel) = GetTaskStatistics();
                var (weekCompleted, weekTotal, weekProgress, goalAchieved) = GetWeeklyProgress();
                var analytics = await _suggestionService.GetSuggestionAnalyticsAsync();

                // Show results
                var message = $"""
                    📊 Advanced Analysis Complete!
                    
                    📋 Task Statistics:
                    • Total: {total} tasks ({percentage:F1}% completion rate)
                    • Completed: {completed} | Pending: {pending}
                    • Most Common Level: {mostCommonLevel}
                    
                    📅 Weekly Progress:
                    • Goal: {CurrentUser.WeeklyGoal} tasks
                    • Completed: {weekCompleted} ({weekProgress:F1}%)
                    • Status: {(goalAchieved ? "🎯 Goal Achieved!" : "📈 Keep Going!")}
                    
                    💡 Suggestions:
                    • Total: {analytics.total} | Active: {analytics.active}
                    • Categories: {analytics.byCategory}
                    • Most Popular: {analytics.mostPopularCategory}
                    
                    🔥 Learning Streak: {CurrentStreak} days
                    
                    This analysis uses modern C# features:
                    ✅ Tuple return types and deconstruction
                    ✅ Advanced LINQ with pattern matching
                    ✅ Async/await for responsive UI
                    ✅ ObservableCollection data binding
                    """;

                MessageBox.Show(message, "Modern C# Features Analysis",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Analysis failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Handles CheckBox Checked event to validate future task completion and show user message
        /// </summary>
        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is LearningTask task)
            {
                // Check if this is a future task
                if (!task.CanBeCompleted)
                {
                    // Prevent the change and show message
                    checkBox.IsChecked = false;

                    MessageBox.Show(
                        $"You cannot mark this task as completed yet.\n\n" +
                        $"Task: {task.Title}\n" +
                        $"Scheduled Date: {task.ScheduledDate:dddd, MMMM dd, yyyy}\n\n" +
                        $"Tasks can only be completed on or after their scheduled date.",
                        "Future Task",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    // Valid completion - update the task
                    task.IsCompleted = true;
                }

                // Prevent the event from bubbling up to the Border (which would open task details)
                e.Handled = true;
            }
        }

        /// <summary>
        /// Handles CheckBox Unchecked event to update task completion status
        /// </summary>
        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is LearningTask task)
            {
                // Update the task completion status
                task.IsCompleted = false;

                // Prevent the event from bubbling up to the Border (which would open task details)
                e.Handled = true;
            }
        }

        /// <summary>
        /// Handles PreviewMouseDown on CheckBox container to show validation message for disabled checkboxes
        /// </summary>
        private void CheckBoxContainer_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is LearningTask task)
            {
                // Check if this is a future task that cannot be completed
                if (!task.CanBeCompleted)
                {
                    MessageBox.Show(
                        $"You cannot mark this task as completed yet.\n\n" +
                        $"Task: {task.Title}\n" +
                        $"Scheduled Date: {task.ScheduledDate:dddd, MMMM dd, yyyy}\n\n" +
                        $"Tasks can only be completed on or after their scheduled date.",
                        "Future Task",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Prevent the event from bubbling up
                    e.Handled = true;
                }
                // If the task can be completed, allow the click to pass through to the checkbox
            }
        }

    }
}