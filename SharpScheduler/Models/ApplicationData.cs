using System;
using System.Collections.Generic;

namespace SharpScheduler.Models
{
    /// <summary>
    /// Represents the complete application data structure for persistence and serialization.
    /// Demonstrates data aggregation patterns, nullable reference types, and collection initialization.
    /// Serves as the root model for JSON serialization/deserialization operations.
    /// </summary>
    public class ApplicationData
    {
        /// <summary>
        /// Gets or sets the user profile information.
        /// Uses nullable reference type to indicate optional user data.
        /// </summary>
        public User? UserProfile { get; set; }

        /// <summary>
        /// Gets or sets the collection of learning tasks.
        /// Demonstrates modern collection initialization syntax with default empty list.
        /// </summary>
        public List<LearningTask> Tasks { get; set; } = new();

        /// <summary>
        /// Gets or sets the collection of learning topic suggestions.
        /// Uses collection initialization for non-null default state.
        /// </summary>
        public List<Suggestion> Suggestions { get; set; } = new();

        /// <summary>
        /// Gets or sets the timestamp when data was last modified.
        /// Automatically initialized with current time for tracking data freshness.
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.Now;


    }
}