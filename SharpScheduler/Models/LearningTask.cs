using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents a learning task with schedule information and completion tracking.
    /// Implements ISchedulable for consistent scheduling interface and INotifyPropertyChanged for UI updates.
    /// </summary>
    public record LearningTask : ISchedulable, INotifyPropertyChanged
    {
        private string title = string.Empty;
        private string description = string.Empty;
        private DateTime scheduledDate = DateTime.Today;
        private bool isCompleted; private TopicLevel level;

        /// <summary>
        /// Default parameterless constructor required for JSON deserialization.
        /// Educational focus: Demonstrates parameterless constructor requirements for serialization frameworks
        /// and record type constructor patterns in modern C#.
        /// </summary>
        public LearningTask() { }        
     
        
        /// <summary>
        /// Creates a new learning task with specified parameters.
        /// </summary>                                         
        /// <param name="title">The task title</param>
        /// <param name="description">Detailed description of the learning task</param>                                         
        /// <param name="scheduledDate">When the task is scheduled to be completed</param>                                        
        /// <param name="level">The difficulty level of the task</param>                                         
        /// <param name="isCompleted">Whether the task is already completed (default: false)</param>
        public LearningTask(string title, string description, DateTime scheduledDate, TopicLevel level, bool isCompleted = false)
        {
            this.title = title;
            this.description = description;
            this.scheduledDate = scheduledDate;
            this.level = level;
            this.isCompleted = isCompleted;
        }        
        
        /// <summary>                 
        /// Gets or sets the task title. Triggers PropertyChanged for WPF data binding.                               
        /// </summary>
        public string Title
        {
            get => title;
            set
            {
                title = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
            }
        }

        /// <summary>
        /// Gets or sets the detailed description of the learning task.
        /// </summary>
        public string Description
        {
            get => description;
            set
            {
                description = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Description)));
            }
        }        
        
        /// <summary>    
        /// Gets or sets the scheduled completion date.    
        /// Also triggers update for CanBeCompleted property to enforce date-based completion rules.            
        /// </summary>
        public DateTime ScheduledDate
        {
            get => scheduledDate;
            set
            {
                scheduledDate = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScheduledDate)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanBeCompleted)));
            }
        }        
        
        /// <summary>        
        /// Gets or sets whether the task has been completed.
        /// </summary>
        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                isCompleted = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
            }
        }        
        
        /// <summary>             
        /// Gets or sets the difficulty level of the learning task.        
        /// </summary>
        public TopicLevel Level
        {
            get => level;
            set
            {
                level = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Level)));
            }
        }        
        
        /// <summary>            
        /// Event fired when any property value changes, enabling WPF data binding updates.                          
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;        
        
        /// <summary>                                                                 
        /// Determines if the task can be completed based on its scheduled date.                                                                   
        /// Tasks can only be completed on or after their scheduled date.                                                                        
        /// </summary>
        public bool CanBeCompleted => ScheduledDate.Date <= DateTime.Today;        
        
        /// <summary>                                                                           
        /// Unique identifier for the task, automatically generated using GUID.                                                                                                                                                    
        /// </summary>
        public string Id { get; init; } = Guid.NewGuid().ToString();        
        
        /// <summary>
        /// Schedules the task for a specific date.
        /// Part of ISchedulable interface implementation.
        /// </summary>
        /// <param name="date">The date to schedule the task</param>
        public void Schedule(DateTime date)
        {
            ScheduledDate = date;
        }        
        
        /// <summary>
        /// Marks the task as completed.
        /// </summary>
        public void MarkCompleted()
        {
            IsCompleted = true;
        }        
        
        /// <summary>
        /// Gets a summary tuple of the task's key information.
        /// </summary>       
        /// <returns>A tuple containing title, scheduled date, and completion status</returns>
        public (string title, DateTime date, bool completed) GetSummary()
        {
            return (Title, ScheduledDate, IsCompleted);
        }
    }    
    
    /// <summary>      
    /// Enumeration representing different difficulty levels for learning tasks.       
    /// Used to categorize and filter tasks by complexity.         
    /// </summary>
    public enum TopicLevel
    {
        Beginner = 0,
        Intermediate = 1,
        Advanced = 2,
        Expert = 3,
        Master = 4
    }
}