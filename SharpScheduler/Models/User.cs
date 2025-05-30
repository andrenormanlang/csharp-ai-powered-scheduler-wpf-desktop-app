using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SharpScheduler.Models
{    /// <summary>
     /// Represents a user profile with learning preferences and goals.
     /// Implements INotifyPropertyChanged for WPF data binding support.
     /// Educational focus: Demonstrates CallerMemberName attribute for automatic property name resolution,
     /// clean property notification patterns, and user profile modeling in educational applications.
     /// </summary>
    public class User : INotifyPropertyChanged
    {
        private string name = string.Empty;
        private string email = string.Empty;
        private string learningGoals = string.Empty;
        private int weeklyGoal = 5; // Default weekly goal of 5 tasks        
         
        /// <summary>
        /// Gets or sets the user's display name.
        /// </summary>
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }        
        
        /// <summary> 
        /// Gets or sets the user's email address.
        /// </summary>
        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }        
        
        /// <summary>     
        /// Gets or sets the user's learning goals and objectives.
        /// </summary>
        public string LearningGoals
        {
            get => learningGoals;
            set
            {
                learningGoals = value;
                OnPropertyChanged();
            }
        }        
        
        /// <summary>     
        /// Gets or sets the user's weekly task completion goal.               
        /// Used for progress tracking and motivation.
        /// </summary>
        public int WeeklyGoal
        {
            get => weeklyGoal;
            set
            {
                weeklyGoal = value;
                OnPropertyChanged();
            }
        }        
        
        /// <summary>       
        /// Event fired when any property value changes, enabling WPF data binding updates.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;        
        
        /// <summary>                                                             
        /// Raises the PropertyChanged event for the specified property.                                                                 
        /// Uses CallerMemberName attribute to automatically get property name at compile time.                                                 
        /// </summary>                                                                 
        /// <param name="propertyName">Name of the property that changed (automatically provided by CallerMemberName)</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}