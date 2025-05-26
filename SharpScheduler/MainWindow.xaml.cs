using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Threading.Tasks;
using SharpScheduler.Models;
using SharpScheduler.Services;
using System.Windows.Controls;
using System.IO;
using Microsoft.Win32;

namespace SharpScheduler
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private DataService _dataService;
        private bool _isDataDirty = false;
        private string _currentFilePath = "applicationData.json";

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
                _isDataDirty = true;
            }
        }

        // Progress tracking
        public int CompletedTasksCount => AllTasks.Count(t => t.IsCompleted);
        public int PendingTasksCount => AllTasks.Count(t => !t.IsCompleted);
        
        public double CompletionPercentage => AllTasks.Any() 
            ? (double)CompletedTasksCount / AllTasks.Count * 100 
            : 0;

        public MainWindow()
        {
            InitializeComponent();
            
            _dataService = new DataService(_currentFilePath);
            currentUser = new User();
            DataContext = this;

            // Call LoadApplicationDataAsync asynchronously but don't block the constructor
            _ = LoadApplicationDataAsync();

            // Register event handler for window closing
            Closing += MainWindow_Closing;
        }

        private async Task LoadApplicationDataAsync()
        {
            try
            {
                if (_dataService.DataFileExists())
                {
                    var data = await _dataService.LoadDataAsync();
                    if (data != null)
                    {
                        if (data.UserProfile != null)
                        {
                            CurrentUser = data.UserProfile;
                        }

                        AllTasks.Clear();
                        foreach (var task in data.Tasks)
                        {
                            AllTasks.Add(task);
                        }

                        UpdateWeeklyTasks();
                        OnPropertyChanged(nameof(CompletedTasksCount));
                        OnPropertyChanged(nameof(PendingTasksCount));
                        OnPropertyChanged(nameof(CompletionPercentage));
                        
                        _isDataDirty = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading application data: {ex.Message}", 
                    "Data Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            if (_isDataDirty)
            {
                var result = MessageBox.Show("Do you want to save your changes before exiting?", 
                    "Save Changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await SaveApplicationDataAsync();
                    }
                    catch (Exception ex)
                    {
                        var saveError = MessageBox.Show($"Failed to save changes: {ex.Message}\nDo you want to exit anyway?",
                            "Save Error", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                        if (saveError == MessageBoxResult.No)
                        {
                            e.Cancel = true;
                        }
                    }
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async void New_Click(object sender, RoutedEventArgs e)
        {
            if (_isDataDirty)
            {
                var result = MessageBox.Show("Do you want to save your changes first?", 
                    "Save Changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Cancel)
                {
                    return;
                }
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await SaveApplicationDataAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", 
                            "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }

            // Clear current data
            AllTasks.Clear();
            WeeklyTasks.Clear();
            currentUser = new User();
            OnPropertyChanged(nameof(CurrentUser));
            _isDataDirty = false;
            _currentFilePath = "applicationData.json";
            _dataService = new DataService(_currentFilePath);
        }

        private async void Open_Click(object sender, RoutedEventArgs e)
        {
            if (_isDataDirty)
            {
                var result = MessageBox.Show("Do you want to save your changes first?", 
                    "Save Changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Cancel)
                {
                    return;
                }
                
                if (result == MessageBoxResult.Yes)
                {
                    await SaveApplicationDataAsync();
                }
            }

            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Open Schedule File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _currentFilePath = openFileDialog.FileName;
                    _dataService = new DataService(_currentFilePath);
                    await LoadApplicationDataAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening file: {ex.Message}", 
                        "Open Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await SaveApplicationDataAsync();
                MessageBox.Show("File saved successfully!", "Save Successful", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", 
                    "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Save Schedule As",
                DefaultExt = "json"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    _currentFilePath = saveFileDialog.FileName;
                    _dataService = new DataService(_currentFilePath);
                    await SaveApplicationDataAsync();
                    MessageBox.Show("File saved successfully!", "Save Successful", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving file: {ex.Message}", 
                        "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sharp Scheduler - Learning Progress Tracker\n\n" +
                "Version 1.0\n" +
                "© 2023 Your Name\n\n" +
                "A WPF application for tracking C# and .NET learning progress.\n" +
                "Created as part of the C# Programming II course.",
                "About Sharp Scheduler",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var newTask = new LearningTask();
            AllTasks.Add(newTask);
            SelectedTask = newTask;
            UpdateWeeklyTasks();
            _isDataDirty = true;
        }

        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask == null) return;
            
            UpdateWeeklyTasks();
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
            OnPropertyChanged(nameof(CompletionPercentage));
            
            _isDataDirty = true;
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

        private async Task SaveApplicationDataAsync()
        {
            try
            {
                var data = new ApplicationData
                {
                    UserProfile = CurrentUser,
                    Tasks = AllTasks.ToList()
                };

                await _dataService.SaveDataAsync(data);
                _isDataDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving application data: {ex.Message}", 
                    "Data Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
                throw; // Re-throw to let caller know save failed
            }
        }

        private async void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            _isDataDirty = true;
            await SaveApplicationDataAsync();
            MessageBox.Show("Profile saved successfully!", "Profile Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void SaveData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await SaveApplicationDataAsync();
                MessageBox.Show("All data saved successfully!", "Data Saved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", 
                    "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void CreateSampleData_Click(object sender, RoutedEventArgs e)
        {
            // Create sample user
            currentUser = new User
            {
                Name = "Jane Doe",
                Email = "jane.doe@example.com",
                LearningGoals = "Master C# and .NET development for web and desktop applications."
            };

            // Create sample tasks
            AllTasks.Clear();
            AllTasks.Add(new LearningTask("WPF Data Binding", "Learn about MVVM pattern and data binding in WPF", DateTime.Today.AddDays(1), TopicLevel.Intermediate));
            AllTasks.Add(new LearningTask("C# Records", "Study the new record types in C# for immutable data", DateTime.Today, TopicLevel.Intermediate, true));
            AllTasks.Add(new LearningTask("LINQ Advanced", "Master LINQ queries for complex data operations", DateTime.Today.AddDays(2), TopicLevel.Advanced));
            AllTasks.Add(new LearningTask("Async Programming", "Learn about Task and async/await patterns", DateTime.Today.AddDays(3), TopicLevel.Advanced));
            AllTasks.Add(new LearningTask("Entity Framework Core", "Database access using EF Core", DateTime.Today.AddDays(5), TopicLevel.Advanced));
            AllTasks.Add(new LearningTask("ASP.NET Core MVC", "Web development with MVC pattern", DateTime.Today.AddDays(7), TopicLevel.Advanced));
            AllTasks.Add(new LearningTask("Azure Services", "Cloud storage and deployment options", DateTime.Today.AddDays(10), TopicLevel.Advanced));
            
            // Update UI
            UpdateWeeklyTasks();
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
            OnPropertyChanged(nameof(CompletionPercentage));
            OnPropertyChanged(nameof(CurrentUser));
            
            // Save the sample data
            await SaveApplicationDataAsync();
            
            MessageBox.Show("Sample data created and saved!", "Sample Data", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private async void LoadSampleData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    Title = "Select a sample data file"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    var data = await _dataService.LoadSampleDataAsync(openFileDialog.FileName);
                    
                    if (data != null)
                    {
                        if (data.UserProfile != null)
                        {
                            CurrentUser = data.UserProfile;
                        }

                        AllTasks.Clear();
                        foreach (var task in data.Tasks)
                        {
                            AllTasks.Add(task);
                        }

                        UpdateWeeklyTasks();
                        OnPropertyChanged(nameof(CompletedTasksCount));
                        OnPropertyChanged(nameof(PendingTasksCount));
                        OnPropertyChanged(nameof(CompletionPercentage));
                        
                        _isDataDirty = true;
                        MessageBox.Show("Sample data loaded successfully!", "Sample Data", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sample data: {ex.Message}", 
                    "Data Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private async void LoadBasicSample_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string samplePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sample-data.json");
                if (!File.Exists(samplePath))
                {
                    MessageBox.Show("Sample data file not found. Please make sure 'sample-data.json' exists in the application directory.", 
                        "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var data = await _dataService.LoadSampleDataAsync(samplePath);
                
                if (data != null)
                {
                    if (data.UserProfile != null)
                    {
                        CurrentUser = data.UserProfile;
                    }

                    AllTasks.Clear();
                    foreach (var task in data.Tasks)
                    {
                        AllTasks.Add(task);
                    }

                    UpdateWeeklyTasks();
                    OnPropertyChanged(nameof(CompletedTasksCount));
                    OnPropertyChanged(nameof(PendingTasksCount));
                    OnPropertyChanged(nameof(CompletionPercentage));
                    
                    _isDataDirty = true;
                    MessageBox.Show("Basic sample data loaded successfully!", "Sample Data", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading basic sample data: {ex.Message}", 
                    "Data Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private async void LoadAdvancedSample_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string samplePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "advanced-courses-data.json");
                if (!File.Exists(samplePath))
                {
                    MessageBox.Show("Advanced sample data file not found. Please make sure 'advanced-courses-data.json' exists in the application directory.", 
                        "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var data = await _dataService.LoadSampleDataAsync(samplePath);
                
                if (data != null)
                {
                    if (data.UserProfile != null)
                    {
                        CurrentUser = data.UserProfile;
                    }

                    AllTasks.Clear();
                    foreach (var task in data.Tasks)
                    {
                        AllTasks.Add(task);
                    }

                    UpdateWeeklyTasks();
                    OnPropertyChanged(nameof(CompletedTasksCount));
                    OnPropertyChanged(nameof(PendingTasksCount));
                    OnPropertyChanged(nameof(CompletionPercentage));
                    
                    _isDataDirty = true;
                    MessageBox.Show("Advanced course sample data loaded successfully!", "Sample Data", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading advanced sample data: {ex.Message}", 
                    "Data Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}