using System.ComponentModel;

namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents task distribution data for a specific difficulty level with progress tracking.
    /// Demonstrates INotifyPropertyChanged implementation, backing fields, and computed properties.
    /// Used for displaying statistical analysis of learning progress across different complexity levels.
    /// </summary>
    public class LevelDistribution : INotifyPropertyChanged
    {
        private string _level = string.Empty;
        private int _count;
        private double _percentage;
        private int _completed;
        private double _completionRate;

        /// <summary>
        /// Gets or sets the level name (e.g., "Beginner", "Intermediate", "Advanced").
        /// Uses property change notification for data binding support in UI components.
        /// </summary>
        public string Level
        {
            get => _level;
            set
            {
                _level = value;
                OnPropertyChanged(nameof(Level));
            }
        }

        /// <summary>
        /// Gets or sets the total count of tasks at this level.
        /// Triggers property change notification for real-time UI updates.
        /// </summary>
        public int Count
        {
            get => _count;
            set
            {
                _count = value;
                OnPropertyChanged(nameof(Count));
            }
        }

        /// <summary>
        /// Gets or sets the percentage of total tasks represented by this level.
        /// Used for displaying proportional distribution in charts and graphs.
        /// </summary>
        public double Percentage
        {
            get => _percentage;
            set
            {
                _percentage = value;
                OnPropertyChanged(nameof(Percentage));
            }
        }

        /// <summary>
        /// Gets or sets the number of completed tasks at this level.
        /// Combined with Count to calculate completion rate for progress analysis.
        /// </summary>
        public int Completed
        {
            get => _completed;
            set
            {
                _completed = value;
                OnPropertyChanged(nameof(Completed));
            }
        }

        /// <summary>
        /// Gets or sets the completion rate (0-100) for tasks at this level.
        /// Demonstrates calculated metrics for educational progress tracking.
        /// </summary>
        public double CompletionRate
        {
            get => _completionRate;
            set
            {
                _completionRate = value;
                OnPropertyChanged(nameof(CompletionRate));
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// Required by INotifyPropertyChanged interface for WPF data binding.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event for the specified property.
        /// Demonstrates the observer pattern implementation for UI synchronization.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
