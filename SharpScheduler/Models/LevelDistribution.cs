using System.ComponentModel;

namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents task distribution data for a specific level
    /// </summary>
    public class LevelDistribution : INotifyPropertyChanged
    {
        private string _level = string.Empty;
        private int _count;
        private double _percentage;
        private int _completed;
        private double _completionRate;

        public string Level
        {
            get => _level;
            set
            {
                _level = value;
                OnPropertyChanged(nameof(Level));
            }
        }

        public int Count
        {
            get => _count;
            set
            {
                _count = value;
                OnPropertyChanged(nameof(Count));
            }
        }

        public double Percentage
        {
            get => _percentage;
            set
            {
                _percentage = value;
                OnPropertyChanged(nameof(Percentage));
            }
        }

        public int Completed
        {
            get => _completed;
            set
            {
                _completed = value;
                OnPropertyChanged(nameof(Completed));
            }
        }

        public double CompletionRate
        {
            get => _completionRate;
            set
            {
                _completionRate = value;
                OnPropertyChanged(nameof(CompletionRate));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
