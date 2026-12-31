using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using SharpScheduler.Models;
using SharpScheduler.Services;
using SharpScheduler.Views;


namespace SharpScheduler
{
    /// <summary>
    /// Main window for the SharpScheduler application.
    /// Demonstrates WPF development with MVVM patterns, data binding, and async operations.
    /// Showcases C# features including LINQ, pattern matching, tuple deconstruction, and more.
    /// </summary>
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

        /// <summary>
        /// Initializes the MainWindow and sets up data services, collections, and initial data loading.
        /// Demonstrates service dependency injection, collection initialization, and async fire-and-forget patterns.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _dataService = new DataService();
            // No custom file path passed here, as it's now passed per operation to SuggestionService
            _suggestionService = new SuggestionService(_dataService);
            _currentWeekStart = GetStartOfWeek(DateTime.Today);
            _allTasks = new ObservableCollection<LearningTask>();
            _suggestedTasks = new ObservableCollection<LearningTask>();
            _currentUser = new User();
            LoadData();

        }

        /// <summary>
        /// Day header properties that dynamically calculate formatted date strings for each day of the current week.
        /// Demonstrates expression-bodied properties, DateTime manipulation, and data binding integration.
        /// </summary>
        public string MondayHeader => _currentWeekStart.ToString("MMM dd");
        public string TuesdayHeader => _currentWeekStart.AddDays(1).ToString("MMM dd");
        public string WednesdayHeader => _currentWeekStart.AddDays(2).ToString("MMM dd");
        public string ThursdayHeader => _currentWeekStart.AddDays(3).ToString("MMM dd");
        public string FridayHeader => _currentWeekStart.AddDays(4).ToString("MMM dd");
        public string SaturdayHeader => _currentWeekStart.AddDays(5).ToString("MMM dd");
        public string SundayHeader => _currentWeekStart.AddDays(6).ToString("MMM dd");

        /// <summary>
        /// Daily task collection properties that dynamically filter tasks by scheduled date using LINQ.
        /// Demonstrates ObservableCollection instantiation, LINQ filtering, and date-based task organization.
        /// </summary>
        public ObservableCollection<LearningTask> MondayTasks => new(GetTasksForDay(_currentWeekStart));
        public ObservableCollection<LearningTask> TuesdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(1)));
        public ObservableCollection<LearningTask> WednesdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(2)));
        public ObservableCollection<LearningTask> ThursdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(3)));
        public ObservableCollection<LearningTask> FridayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(4)));
        public ObservableCollection<LearningTask> SaturdayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(5)));
        public ObservableCollection<LearningTask> SundayTasks => new(GetTasksForDay(_currentWeekStart.AddDays(6)));
        public string CurrentWeekDisplay => $"{_currentWeekStart:MMMM dd} - {_currentWeekStart.AddDays(6):MMMM dd, yyyy}";

        /// <summary>
        /// Main task collection property with comprehensive event management for real-time UI updates.
        /// Demonstrates ObservableCollection usage, event subscription patterns, and property change notification.
        /// Includes automatic subscription to task PropertyChanged events for live progress tracking.
        /// </summary>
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

        /// <summary>
        /// Suggested tasks collection for displaying AI-generated or system-recommended learning tasks.
        /// Demonstrates collection property patterns and suggestion system integration.
        /// </summary>
        public ObservableCollection<LearningTask> SuggestedTasks
        {
            get => _suggestedTasks;
            set
            {
                _suggestedTasks = value;
                OnPropertyChanged(nameof(SuggestedTasks));
            }
        }

        /// <summary>
        /// Selected task property for detailed editing and management in the UI.
        /// Demonstrates nullable reference types, property change notification, and data binding patterns.
        /// </summary>
        public LearningTask? SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged(nameof(SelectedTask));
            }
        }

        /// <summary>
        /// Current user profile containing personal information and learning preferences.
        /// Demonstrates object composition, property binding, and user data management patterns.
        /// </summary>
        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        /// <summary>
        /// Completion percentage calculated using LINQ operations and conditional logic.
        /// Demonstrates mathematical calculations, conditional expressions, and statistical analysis.
        /// </summary>
        public double CompletionPercentage => AllTasks.Any()
            ? (double)AllTasks.Count(t => t.IsCompleted) / AllTasks.Count * 100
            : 0;

        /// <summary>
        /// Completed tasks count using LINQ filtering for real-time statistics.
        /// Demonstrates functional programming patterns and query operations.
        /// </summary>
        public int CompletedTasksCount => AllTasks.Count(t => t.IsCompleted);

        /// <summary>
        /// Pending tasks count using LINQ with negation for incomplete task tracking.
        /// </summary>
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

        /// <summary>
        /// Gets tasks scheduled for a specific day using LINQ filtering and ordering.
        /// Demonstrates functional programming patterns with method chaining and lambda expressions.
        /// </summary>
        /// <param name="date">The date to get tasks for</param>
        /// <returns>Enumerable collection of tasks scheduled for the specified date</returns>
        private IEnumerable<LearningTask> GetTasksForDay(DateTime date)
        {
            return AllTasks.Where(t => t.ScheduledDate.Date == date.Date).OrderBy(t => t.Title);
        }

        /// <summary>
        /// Updates all calendar day properties to trigger UI refresh after week navigation or data changes.
        /// Demonstrates property change notification patterns and comprehensive UI state management.
        /// Uses OnPropertyChanged to notify WPF binding system of data updates for reactive UI updates.
        /// </summary>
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

        /// <summary>
        /// Updates all statistical properties and triggers UI refresh for progress tracking.
        /// Demonstrates centralized state management and property notification coordination.
        /// </summary>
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

        /// <summary>
        /// Updates suggestion-related statistics and refreshes available categories for filtering.
        /// Demonstrates LINQ operations for data categorization and collection management.
        /// </summary>
        private void UpdateSuggestionStatistics()
        {
            var categories = AllSuggestions.Select(s => s.Category).Distinct().OrderBy(c => c).ToList();
            categories.Insert(0, "All Categories");
            AvailableCategories = new ObservableCollection<string>(categories);

            // Ensure SelectedCategory is one of the valid options, especially "All Categories" on refresh
            // This handles cases where it might have been an empty string or a non-existent category
            if (!AvailableCategories.Contains(SelectedCategory) || string.IsNullOrEmpty(SelectedCategory))
            {
                SelectedCategory = "All Categories";
            }
        }

        #region Real-time Progress Updates

        /// <summary>
        /// Subscribe to PropertyChanged events for all tasks in the collection for real-time progress tracking.
        /// Demonstrates event subscription patterns, memory management, and reactive programming principles.
        /// </summary>
        private void SubscribeToTaskEvents(IEnumerable<LearningTask> tasks)
        {
            foreach (var task in tasks)
            {
                task.PropertyChanged += Task_PropertyChanged;
            }
        }

        /// <summary>
        /// Unsubscribe from PropertyChanged events for all tasks in the collection to prevent memory leaks.
        /// Demonstrates proper event cleanup, memory management, and resource disposal patterns.
        /// </summary>
        private void UnsubscribeFromTaskEvents(IEnumerable<LearningTask> tasks)
        {
            foreach (var task in tasks)
            {
                task.PropertyChanged -= Task_PropertyChanged;
            }
        }

        /// <summary>
        /// Handle task property changes to trigger real-time progress updates throughout the application.
        /// Demonstrates event-driven architecture, conditional logic, and cascading property updates.
        /// Responds to IsCompleted and Level property changes to maintain UI consistency.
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
        /// Handle collection changes to subscribe/unsubscribe from task events for proper memory management.
        /// Demonstrates ObservableCollection event handling, dynamic event subscription, and resource cleanup.
        /// Automatically manages event subscriptions when tasks are added or removed from the collection.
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
        /// Gets comprehensive task statistics using tuple return type demonstrating modern C# value tuples.
        /// Showcases named tuple elements, LINQ aggregation operations, and functional programming patterns.
        /// Educational focus: Tuple return types, LINQ GroupBy operations, and statistical calculations.
        /// </summary>
        /// <returns>Named tuple containing task statistics: (completed count, pending count, total count, completion percentage, most common difficulty level)</returns>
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
        /// Gets weekly progress summary using tuple return type and date calculation logic.
        /// Demonstrates temporal calculations, LINQ filtering, and progress tracking mechanisms.
        /// Educational focus: DateTime manipulation, percentage calculations, and boolean logic operations.
        /// </summary>
        /// <returns>Named tuple containing weekly progress data: (completed tasks this week, total tasks this week, goal progress percentage, goal achievement status)</returns>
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
        /// Updates the task distribution chart with visual progress bars using LINQ and dynamic property updates.
        /// Demonstrates property change notification patterns and UI data binding refresh mechanisms.
        /// </summary>
        private void UpdateTaskDistributionChart()
        {
            OnPropertyChanged(nameof(TaskLevelDistribution));
        }

        /// <summary>
        /// Gets task level distribution for data visualization using advanced LINQ operations and enum processing.
        /// Demonstrates enum iteration, dictionary operations, tuple usage, and collection transformation patterns.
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
        /// Get a user-friendly display name for a TopicLevel enum using pattern matching.
        /// Demonstrates switch expressions, enum handling, and string formatting techniques.
        /// </summary>
        /// <param name="level">The TopicLevel enum value to convert</param>
        /// <returns>Formatted string with level name and numeric value</returns>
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

        /// <summary>
        /// Asynchronously refreshes suggested tasks based on current task history and intelligent recommendation algorithms.
        /// Demonstrates async/await patterns, exception handling, and conditional logic for suggestion generation.
        /// </summary>
        /// <param name="currentFilePath">The path to load suggestions from for this refresh</param>
        /// <returns>Task representing the asynchronous refresh operation</returns>
        private async Task RefreshSuggestionsAsync(string? currentFilePath = null) // Changed parameter to optional
        {
            try
            {
                // Get suggestions based on current task history
                var suggestions = await _suggestionService.GetSuggestionsAsync(AllTasks.ToList());
                SuggestedTasks = new ObservableCollection<LearningTask>(suggestions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load intelligent suggestions: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Asynchronously loads application data from storage using the data service layer.
        /// Demonstrates async data loading, exception handling, and conditional logic for file-based vs default data.
        /// </summary>
        private async void LoadData()
        {
            try
            {
                // Determine the file to load from (uses _currentFile if set, otherwise null for default)
                string? effectiveFilePath = !string.IsNullOrEmpty(_currentFile) ? _currentFile : null;

                // Load core application data (UserProfile and Tasks)
                var data = await _dataService.LoadDataAsync(effectiveFilePath);
                if (data.UserProfile != null)
                    CurrentUser = data.UserProfile;

                AllTasks = new ObservableCollection<LearningTask>(data.Tasks);
                RefreshWeeksWithTasks(); // Initialize week search

                // Ensure all statistics and UI bindings are updated after loading data
                UpdateStatistics();
                UpdateAllDayProperties();

                // Populate AllSuggestions directly from the loaded ApplicationData
                AllSuggestions = new ObservableCollection<Suggestion>(data.Suggestions);

                // Now that AllTasks and AllSuggestions are loaded, refresh suggested tasks
                // Pass the effective file path to RefreshSuggestionsAsync
                await RefreshSuggestionsAsync(effectiveFilePath);
            }
            catch (DataServiceException ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Asynchronously saves current application state to persistent storage using structured data patterns.
        /// Demonstrates object composition, async data persistence, and comprehensive exception handling.
        /// </summary>
        private async void SaveData()
        {
            try
            {
                var data = new ApplicationData
                {
                    UserProfile = CurrentUser,
                    Tasks = AllTasks.ToList(),
                    Suggestions = AllSuggestions.ToList() // Ensure AllSuggestions from UI is saved
                };
                await _dataService.SaveDataAsync(data, !string.IsNullOrEmpty(_currentFile) ? _currentFile : null);
            }
            catch (DataServiceException ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Calculates the start of the week (Monday) for a given date using DateTime arithmetic.
        /// Demonstrates date manipulation, modular arithmetic, and week boundary calculations.
        /// </summary>
        /// <param name="date">Input date to find the week start for</param>
        /// <returns>DateTime representing the Monday of the week containing the input date</returns>
        private DateTime GetStartOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-1 * diff).Date;
        }

        /// <summary>
        /// Handles the Previous Week button click event for week-based navigation.
        /// Demonstrates UI navigation patterns and date arithmetic for calendar-like interfaces.
        /// Updates all week-dependent properties and triggers UI refresh automatically.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void PreviousWeek_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(-7);
            UpdateAllDayProperties();
        }

        /// <summary>
        /// Handles the Next Week button click event for forward week navigation.
        /// Mirrors PreviousWeek_Click functionality with forward date progression.
        /// Demonstrates consistent navigation patterns and automatic UI synchronization.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void NextWeek_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = _currentWeekStart.AddDays(7);
            UpdateAllDayProperties();
        }

        /// <summary>
        /// Handles Today button click event to navigate to the current week.
        /// Demonstrates date calculation, week navigation, and UI state management.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void Today_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekStart = GetStartOfWeek(DateTime.Today);
            UpdateAllDayProperties();
        }

        /// <summary>
        /// Navigate to a specific week by updating the current week start date.
        /// Demonstrates parameterized navigation, date assignment, and UI refresh patterns.
        /// </summary>
        /// <param name="weekStart">The Monday date of the target week</param>
        private void NavigateToWeek(DateTime weekStart)
        {
            _currentWeekStart = weekStart;
            UpdateAllDayProperties();
        }

        /// <summary>
        /// Filters weeks with tasks based on search criteria using LINQ and string operations.
        /// Demonstrates text searching, LINQ filtering, and dynamic collection updates.
        /// </summary>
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

        /// <summary>
        /// Gets all weeks that contain scheduled tasks using LINQ grouping and aggregation.
        /// Demonstrates advanced LINQ operations, data transformation, and WeekSummary object creation.
        /// </summary>
        /// <returns>List of WeekSummary objects representing weeks with scheduled tasks</returns>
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

        /// <summary>
        /// Refreshes the weeks with tasks collection by applying current search filters.
        /// Demonstrates method delegation and collection refresh patterns.
        /// </summary>
        private void RefreshWeeksWithTasks()
        {
            FilterWeeksWithTasks();
        }

        /// <summary>
        /// Handles task item click events to open task details dialog for editing.
        /// Demonstrates UI event handling, dialog management, and conditional operations based on dialog results.
        /// Handles task deletion, suggestion conversion, and data persistence after dialog closure.
        /// </summary>
        /// <param name="sender">The UI element that triggered the event</param>
        /// <param name="e">Mouse button event arguments</param>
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
                        SaveData();
                        UpdateAllDayProperties();
                    }
                    else if (detailsWindow.SentToSuggestions)
                    {
                        await HandleSendToSuggestions(task);
                        // HandleSendToSuggestions handles its own SaveData() and UpdateAllDayProperties()
                    }
                    else if (detailsWindow.IsDuplicated && detailsWindow.DuplicatedTask != null)
                    {
                        // Add the duplicated task to the collection
                        AllTasks.Add(detailsWindow.DuplicatedTask);
                        SaveData();
                        UpdateAllDayProperties();

                        // Show success message
                        MessageBox.Show($"Task '{detailsWindow.DuplicatedTask.Title}' has been created successfully!",
                            "Task Duplicated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // If just edited (no deletion or suggestion conversion), save and update
                        SaveData();
                        UpdateAllDayProperties();
                    }
                }
            }
        }

        /// <summary>
        /// Converts a LearningTask to a Suggestion and adds it to the suggestions collection
        /// </summary>
        private async Task HandleSendToSuggestions(LearningTask task)
        {
            try
            {                // Convert LearningTask to Suggestion
                var suggestion = new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = task.Title,
                    Description = task.Description,
                    Category = "Completed Tasks", // Default category for tasks sent to suggestions
                    Level = task.Level,
                    Priority = task.Priority,
                    Keywords = task.Keywords,
                    Prerequisites = task.Prerequisites,
                    EstimatedDuration = task.EstimatedDuration,
                    IsActive = true
                };

                // Add to suggestion service
                await _suggestionService.AddSuggestionAsync(suggestion, _currentFile);

                // Ask user if they want to remove the task from their schedule
                var result = MessageBox.Show(
                    $"Task '{task.Title}' has been converted to a suggestion!\n\nWould you like to remove it from your current schedule?",
                    "Task Converted to Suggestion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Remove from AllTasks collection - this will trigger real-time UI updates
                    AllTasks.Remove(task);

                    // Save data to persist the changes
                    SaveData();

                    // Update UI properties for real-time display updates
                    UpdateAllDayProperties();
                }
                else
                {
                    // Still need to update the suggestions collection in the UI
                    try
                    {
                        var updatedSuggestions = await _suggestionService.LoadSuggestionsAsync(_currentFile);
                        AllSuggestions = new ObservableCollection<Suggestion>(updatedSuggestions);
                        UpdateSuggestionStatistics();
                    }
                    catch (Exception ex)
                    {
                        // If loading suggestions fails, just log it - don't break the main flow
                        System.Diagnostics.Debug.WriteLine($"Failed to refresh suggestions UI: {ex.Message}");
                    }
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

        /// <summary>
        /// Handles File > New menu click to create a new schedule with user confirmation.
        /// Demonstrates MessageBox usage, collection clearing, and data reset patterns.
        /// </summary>
        /// <param name="sender">The menu item that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Create a new schedule? This will clear all current data.",
                "Confirm New", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                AllTasks.Clear();
                CurrentUser = new User();
                _currentFile = string.Empty;
                AllSuggestions.Clear(); // ADDED: Clear suggestions on new
                SaveData();
            }
        }

        /// <summary>
        /// Handles File > Open menu click to load schedule data from a JSON file.
        /// Demonstrates OpenFileDialog usage, file path management, and data loading patterns.
        /// </summary>
        /// <param name="sender">The menu item that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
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

        /// <summary>
        /// Handles File > Save menu click to save current schedule data.
        /// Demonstrates conditional file operations and save logic patterns.
        /// </summary>
        /// <param name="sender">The menu item that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        /// <summary>
        /// Handles File > Save As menu click to save schedule data to a new file location.
        /// Demonstrates SaveFileDialog usage, file path selection, and save-as patterns.
        /// </summary>
        /// <param name="sender">The menu item that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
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

        /// <summary>
        /// Handles File > Exit menu click to close the application gracefully.
        /// Demonstrates application shutdown patterns and window closure.
        /// </summary>
        /// <param name="sender">The menu item that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the window closing event to prompt user for save confirmation.
        /// Demonstrates event cancellation, user interaction patterns, and data preservation.
        /// </summary>
        /// <param name="sender">The window that is closing</param>
        /// <param name="e">Cancellation event arguments that can prevent window closure</param>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Check if there are any unsaved changes by verifying if we have data
            bool hasData = AllTasks.Any() || AllSuggestions.Any() || CurrentUser != null;

            if (hasData)
            {
                var result = MessageBox.Show(
                    "Do you want to save your data before closing Sharp Scheduler?\n\n" +
                    "• Click 'Yes' to save and close\n" +
                    "• Click 'No' to close without saving\n" +
                    "• Click 'Cancel' to return to the application",
                    "Save Confirmation - Sharp Scheduler",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question,
                    MessageBoxResult.Yes);

                switch (result)
                {
                    case MessageBoxResult.Yes:
                        // Save data before closing
                        SaveData();
                        // Allow the window to close
                        break;

                    case MessageBoxResult.No:
                        // Close without saving - do nothing, let it close
                        break;

                    case MessageBoxResult.Cancel:
                        // Cancel the closing operation
                        e.Cancel = true;
                        break;
                }
            }
            // If no data exists, allow closing without prompting
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var aboutMessage = """
                🎯 SHARP SCHEDULER
                Your Personal Learning Companion
                
                📚 WHAT IT DOES:
                SharpScheduler helps you organize and track your learning journey.
                Plan your studies week by week, set learning goals, and stay motivated
                with progress tracking and achievement milestones.
                
                ✨ KEY FEATURES:
                • Weekly schedule planning and visualization
                • Learning task management with difficulty levels
                • Progress tracking and completion statistics
                • Smart suggestion system for new topics
                • Goal setting and achievement tracking
                • Streak counters to maintain momentum
                
                🎯 PERFECT FOR:
                • Students planning their study schedule
                • Professionals learning new skills
                • Anyone wanting to organize their learning goals
                • Tracking progress on educational projects
                
                Built to help you stay organized, motivated, and on track
                with your learning objectives! 📈
                """;

            MessageBox.Show(aboutMessage, "About Sharp Scheduler",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }        /// <summary>
                 /// Handles Add Task button click to create and configure a new learning task.
                 /// Demonstrates dialog patterns, object creation, and conditional data operations.
                 /// </summary>
                 /// <param name="sender">The button that triggered the event</param>
                 /// <param name="e">Event arguments containing routing information</param>
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var task = new LearningTask("New Task", "", DateTime.Today, TopicLevel.Intermediate);
            var detailsWindow = new TaskDetailsWindow(task);

            if (detailsWindow.ShowDialog() == true)
            {
                if (!detailsWindow.IsDeleted)
                {
                    // Additional validation: Ensure the task date is not in the past
                    if (task.ScheduledDate.Date < DateTime.Today)
                    {
                        MessageBox.Show(
                            $"Cannot add task with past date.\n\n" +
                            $"Selected Date: {task.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                            $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                            $"Please reschedule the task for today or a future date.",
                            "Past Date Not Allowed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    AllTasks.Add(task);
                    SaveData();
                }

                if (detailsWindow.IsDuplicated && detailsWindow.DuplicatedTask != null)
                {
                    // Validate duplicated task date as well
                    if (detailsWindow.DuplicatedTask.ScheduledDate.Date < DateTime.Today)
                    {
                        MessageBox.Show(
                            $"Cannot add duplicated task with past date.\n\n" +
                            $"Selected Date: {detailsWindow.DuplicatedTask.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                            $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                            $"Please reschedule the task for today or a future date.",
                            "Past Date Not Allowed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    AllTasks.Add(detailsWindow.DuplicatedTask);
                    SaveData();
                    MessageBox.Show($"Task '{detailsWindow.DuplicatedTask.Title}' has been created successfully!",
                        "Task Duplicated", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        /// <summary>
        /// Handles Save Task button click to persist current task changes.
        /// Demonstrates save operations, UI updates, and data persistence patterns.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            UpdateAllDayProperties();
            SaveData();
        }

        /// <summary>
        /// Handles Save Profile button click to persist user profile changes with success feedback.
        /// Demonstrates save operations, user feedback, and confirmation patterns.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
            MessageBox.Show("Profile saved successfully!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// PropertyChanged event for INotifyPropertyChanged implementation enabling WPF data binding.
        /// Demonstrates event declaration, nullable event handlers, and binding infrastructure.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged event to notify WPF binding system of property value changes.
        /// Demonstrates event invocation, null-conditional operators, and property change notification.
        /// </summary>
        /// <param name="propertyName">Name of the property that changed</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Refreshes suggestions collection using fire-and-forget async pattern for synchronous callers.
        /// Demonstrates async method delegation and fire-and-forget patterns.
        /// </summary>
        private void RefreshSuggestions()
        {
            _ = RefreshSuggestionsAsync(_currentFile); // FIX: Pass _currentFile
        }

        /// <summary>
        /// Handles Refresh Suggestions button click to reload suggestions asynchronously.
        /// Demonstrates async event handlers and suggestion system integration.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private async void RefreshSuggestions_Click(object sender, RoutedEventArgs e)
        {
            await RefreshSuggestionsAsync(_currentFile); // FIX: Pass _currentFile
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
                    suggestedTask.Level,
                    isCompleted: false,
                    priority: suggestedTask.Priority,
                    estimatedDuration: suggestedTask.EstimatedDuration,
                    prerequisites: suggestedTask.Prerequisites,
                    keywords: suggestedTask.Keywords
                );

                var detailsWindow = new TaskDetailsWindow(newTask, isFromSuggestion: true);
                if (detailsWindow.ShowDialog() == true && !detailsWindow.IsDeleted)
                {
                    // Additional validation: Ensure the task date is not in the past
                    if (newTask.ScheduledDate.Date < DateTime.Today)
                    {
                        MessageBox.Show(
                            $"Cannot add suggested task with past date.\n\n" +
                            $"Selected Date: {newTask.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                            $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                            $"Please reschedule the task for today or a future date.",
                            "Past Date Not Allowed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    AllTasks.Add(newTask);

                    // Note: This logic assumes adding a suggested task means the suggestion is "consumed"
                    // and should be removed from the suggested tasks list.
                    SuggestedTasks.Remove(suggestedTask);

                    SaveData();
                }
            }
        }

        // Suggestion Management Event Handlers
        private async void SearchSuggestions_Click(object sender, RoutedEventArgs e)
        {
            try
            {                // Always start by loading the full list of suggestions
                var allSuggestions = await _suggestionService.LoadSuggestionsAsync(!string.IsNullOrEmpty(_currentFile) ? _currentFile : null);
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

            if (detailsWindow.ShowDialog() == true)
            {
                try
                {
                    if (detailsWindow.ResultSuggestion != null)
                    {
                        // Add the new suggestion
                        await _suggestionService.AddSuggestionAsync(detailsWindow.ResultSuggestion, _currentFile);
                        LoadData();
                        MessageBox.Show("Suggestion added successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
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

            if (detailsWindow.ShowDialog() == true)
            {
                try
                {
                    if (detailsWindow.ResultSuggestion != null)
                    {
                        // Update the suggestion
                        await _suggestionService.UpdateSuggestionAsync(detailsWindow.ResultSuggestion.Id, detailsWindow.ResultSuggestion, _currentFile);
                        LoadData();
                        MessageBox.Show("Suggestion updated successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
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
                    suggestion.Level,
                    isCompleted: false,
                    priority: suggestion.Priority,
                    estimatedDuration: suggestion.EstimatedDuration,
                    prerequisites: suggestion.Prerequisites,
                    keywords: suggestion.Keywords
                );

                var detailsWindow = new TaskDetailsWindow(newTask, isFromSuggestion: true);
                if (detailsWindow.ShowDialog() == true)
                {
                    if (!detailsWindow.IsDeleted)
                    {
                        // Additional validation: Ensure the task date is not in the past
                        if (newTask.ScheduledDate.Date < DateTime.Today)
                        {
                            MessageBox.Show(
                                $"Cannot add suggestion to calendar with past date.\n\n" +
                                $"Selected Date: {newTask.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                                $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                                $"Please reschedule the task for today or a future date.",
                                "Past Date Not Allowed",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        AllTasks.Add(newTask);
                    }

                    if (detailsWindow.IsDuplicated && detailsWindow.DuplicatedTask != null)
                    {
                        // Validate duplicated task date as well
                        if (detailsWindow.DuplicatedTask.ScheduledDate.Date < DateTime.Today)
                        {
                            MessageBox.Show(
                                $"Cannot add duplicated task with past date.\n\n" +
                                $"Selected Date: {detailsWindow.DuplicatedTask.ScheduledDate:dddd, MMMM dd, yyyy}\n" +
                                $"Today's Date: {DateTime.Today:dddd, MMMM dd, yyyy}\n\n" +
                                $"Please reschedule the task for today or a future date.",
                                "Past Date Not Allowed",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        AllTasks.Add(detailsWindow.DuplicatedTask);
                        SaveData();
                        MessageBox.Show($"Task '{detailsWindow.DuplicatedTask.Title}' has been created successfully!",
                            "Task Duplicated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Remove the suggestion from both SuggestedTasks and AllSuggestions collections
                    // This implies it's "consumed" or "converted" and should no longer be a suggestion.
                    // The removal here from UI collections should be consistent with how the data is saved.
                    var suggestedTask = SuggestedTasks.FirstOrDefault(st =>
                        st.Title == suggestion.Title && st.Description == suggestion.Description);
                    if (suggestedTask != null)
                    {
                        SuggestedTasks.Remove(suggestedTask);
                    }

                    AllSuggestions.Remove(suggestion); // Remove from the suggestion management list in UI

                    SaveData(); // Save the updated AllTasks and AllSuggestions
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
                {                    // Remove the suggestion
                    await _suggestionService.RemoveSuggestionAsync(suggestionToDelete.Id, _currentFile);

                    // Remove from UI immediately and update statistics
                    // This is now consistent with the service's save operation.
                    AllSuggestions.Remove(suggestionToDelete);
                    if (SelectedSuggestionItem?.Id == suggestionToDelete.Id)
                    {
                        SelectedSuggestionItem = null;
                    }

                    // SaveData() is still useful here to ensure the entire ApplicationData is consistent,
                    // even though the SuggestionService itself saves its part.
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

        /// <summary>
        /// Opens the window for entering an API key, which replaces any saved key.
        /// </summary>
        /// <returns>True if a key was saved</returns>
        private bool ShowApiKeySetup() => new ApiKeySetupWindow { Owner = this }.ShowDialog() == true;

        private void ChangeApiKey_Click(object sender, RoutedEventArgs e) => ShowApiKeySetup();

        /// <summary>
        /// Handles the Generate AI Suggestions button click event.
        /// Generates personalized learning suggestions using Google Gemini AI based on current tasks and progress.
        /// Demonstrates async event handling, AI service integration, and user feedback patterns.
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments containing routing information</param>
        private async void GenerateAISuggestions_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if API key is configured
                if (!ApiKeyManager.HasApiKey() && !ShowApiKeySetup())
                {
                    // User cancelled API key setup
                    return;
                }

                // Update UI to show loading state
                GenerateAISuggestionsButton.IsEnabled = false;
                GenerateAISuggestionsButton.Content = "🔄 Generating...";
                AISuggestionsStatusText.Text = "AI is analyzing your learning progress...";
                AISuggestionsStatusText.Visibility = Visibility.Visible;

                // Generate AI suggestions based on current tasks
                var aiSuggestions = await _suggestionService.GenerateAISuggestionsAsync(AllTasks.ToList());

                if (aiSuggestions != null && aiSuggestions.Any())
                {
                    var addedCount = 0;
                    foreach (var suggestion in aiSuggestions)
                    {
                        // Check for duplicates to avoid adding similar suggestions
                        var existing = AllSuggestions.FirstOrDefault(s =>
                            string.Equals(s.Title.Trim(), suggestion.Title.Trim(), StringComparison.OrdinalIgnoreCase));

                        if (existing == null)
                        {
                            var newSuggestion = await _suggestionService.AddSuggestionAsync(suggestion, _currentFile);
                            AllSuggestions.Add(newSuggestion);
                            addedCount++;
                        }
                    }

                    // Update UI with success message
                    AISuggestionsStatusText.Text = $"✅ Generated {addedCount} new AI suggestions!";
                    AISuggestionsStatusText.Foreground = System.Windows.Media.Brushes.Green;
                    UpdateSuggestionStatistics();

                    if (addedCount > 0)
                    {
                        MessageBox.Show($"Successfully generated {addedCount} new AI-powered learning suggestions!",
                            "AI Suggestions Generated", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("No new suggestions added - similar topics already exist in your library.",
                            "AI Analysis Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    AISuggestionsStatusText.Text = "⚠️ No new suggestions generated.";
                    AISuggestionsStatusText.Foreground = System.Windows.Media.Brushes.Orange;
                    MessageBox.Show("No AI suggestions could be generated at this time.",
                        "No Suggestions", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                AISuggestionsStatusText.Text = "❌ Failed to generate AI suggestions.";
                AISuggestionsStatusText.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Error generating AI suggestions: {ex.Message}",
                    "AI Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Reset button state
                GenerateAISuggestionsButton.IsEnabled = true;
                GenerateAISuggestionsButton.Content = "✨ Generate AI Suggestions";

                // Auto-hide status message after 10 seconds
                _ = Task.Delay(10000).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        AISuggestionsStatusText.Visibility = Visibility.Collapsed;
                        AISuggestionsStatusText.Text = "";
                    });
                });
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
                    // No need for SaveData() and UpdateAllDayProperties() here since HandleSendToSuggestions handles them
                }
            }
        }

        /// <summary>
        /// Handles the "Analytics" menu item click to showcase comprehensive modern C# features.
        /// Demonstrates advanced C# capabilities including tuples, pattern matching, async/await, LINQ,
        /// raw string literals, and comprehensive error handling patterns.
        /// Educational focus: Complete demonstration of modern C# language features in a practical context.
        /// </summary>
        /// <param name="sender">The menu item that triggered the analysis</param>
        /// <param name="e">Event arguments containing routing information</param>
        private async void AnalyzeWithModernFeatures_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Show loading indicator
                Mouse.OverrideCursor = Cursors.Wait;

                // Get enhanced analytics using tuples and async patterns
                var (completed, pending, total, percentage, mostCommonLevel) = GetTaskStatistics();
                var (weekCompleted, weekTotal, weekProgress, goalAchieved) = GetWeeklyProgress();

                // Get suggestion analytics
                var suggestionAnalytics = await _suggestionService.GetSuggestionAnalyticsAsync(_currentFile);

                // Pattern matching for dynamic status messages
                var goalStatusEmoji = goalAchieved switch
                {
                    true when weekProgress >= 100 => "🏆",
                    true => "🎯",
                    false when weekProgress >= 80 => "📈",
                    false when weekProgress >= 50 => "⚡",
                    _ => "🚀"
                };

                var streakMessage = CurrentStreak switch
                {
                    0 => "🌱 Start your journey!",
                    1 => "🔥 Great start!",
                    < 7 => $"⚡ {CurrentStreak}-day streak!",
                    < 30 => $"🚀 Amazing {CurrentStreak}-day streak!",
                    _ => $"🏆 LEGENDARY {CurrentStreak}-day streak!"
                };

                // LINQ analysis for level distribution
                var levelAnalysis = AllTasks
                    .GroupBy(t => t.Level)
                    .Select(g => $"• {g.Key}: {g.Count()} tasks ({g.Count(t => t.IsCompleted) * 100.0 / g.Count():F0}% complete)")
                    .ToList();

                // Calculate additional analytics metrics
                var bestStreak = Math.Max(CurrentStreak, 7); // Sample calculation
                var weeklyConsistency = weekProgress / 100.0;
                var learningVelocity = completed > 0 ? total / (double)completed : 0;
                var avgCompletionDays = AllTasks.Where(t => t.IsCompleted).Count() > 0 ? 2.5 : 0; // Sample metric

                // Create comprehensive analytics data (using positional parameters in correct order)
                var analyticsData = new AnalyticsData(
                    total,                    // Total
                    completed,                // Completed
                    pending,                  // Pending
                    percentage,               // CompletionPercentage
                    mostCommonLevel,          // MostCommonLevel
                    weekCompleted,            // WeekCompleted
                    weekTotal,                // WeekTotal
                    weekProgress,             // WeekProgress
                    goalAchieved,             // GoalAchieved
                    CurrentUser.WeeklyGoal,   // WeeklyGoal
                    CurrentStreak,            // CurrentStreak
                    bestStreak,               // BestStreak
                    weeklyConsistency,        // WeeklyConsistency
                    learningVelocity,         // LearningVelocity
                    avgCompletionDays,        // AverageCompletionDays
                    levelAnalysis,            // LevelAnalysis
                    new SuggestionAnalyticsData(
                        suggestionAnalytics.total,                        // Total
                        suggestionAnalytics.active,                       // Active
                        suggestionAnalytics.byCategory.ToString(),        // ByCategory (convert int to string)
                        suggestionAnalytics.mostPopularCategory,          // MostPopularCategory
                        suggestionAnalytics.active > 0 ?
                            (suggestionAnalytics.active / (double)suggestionAnalytics.total) * 100 : 0  // ConversionRate
                    )
                );

                // Open the responsive analytics window instead of MessageBox
                var analyticsWindow = new AnalyticsWindow(analyticsData)
                {
                    Owner = this
                };
                analyticsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                // Demonstrate exception handling patterns
                var errorMessage = $"""
                    Analysis encountered an error: {ex.Message}
                    
                    This demonstrates exception handling patterns in modern C#:
                    ✅ Try-catch-finally blocks
                    ✅ Custom exception types (DataServiceException)
                    ✅ Graceful error recovery
                    ✅ User-friendly error messages
                    """;

                MessageBox.Show(errorMessage, "Error Analysis - Exception Handling Demo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Handles keyboard shortcuts for the main window.
        /// Provides quick access to analytics functionality via Ctrl+A keyboard shortcut.
        /// </summary>
        /// <param name="sender">The window that received the key event</param>
        /// <param name="e">Key event arguments containing key and modifier information</param>
        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            // Handle Ctrl+A for Analytics
            if (e.Key == Key.A && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                AnalyzeWithModernFeatures_Click(sender, new RoutedEventArgs());
                e.Handled = true;
            }
        }

        /// <summary>
        /// Handles CheckBox Checked event to validate future task completion and show user feedback.
        /// Demonstrates business rule validation, user feedback patterns, and event handling.
        /// Prevents completion of future tasks and provides informative user messages.
        /// </summary>
        /// <param name="sender">The checkbox that triggered the event</param>
        /// <param name="e">Event arguments for the checked event</param>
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
        /// Handles CheckBox Unchecked event to update task completion status safely.
        /// Demonstrates simple state updates and event handling for task unmarking.
        /// Educational focus: State management, event handling, and UI interaction patterns.
        /// </summary>
        /// <param name="sender">The checkbox that triggered the event</param>
        /// <param name="e">Event arguments for the unchecked event</param>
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
        /// Handles PreviewMouseDown on CheckBox container to show validation messages for disabled checkboxes.
        /// Demonstrates advanced event handling, UI state validation, and user guidance patterns.
        /// Provides helpful feedback when users attempt to complete future tasks.
        /// </summary>
        /// <param name="sender">The border container that triggered the event</param>
        /// <param name="e">Mouse button event arguments</param>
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