using System;
using System.Collections.Generic;

namespace SharpScheduler.Models
{
    public class ApplicationData
    {
        public User? UserProfile { get; set; }
        public List<LearningTask> Tasks { get; set; } = new();
        public List<Suggestion> Suggestions { get; set; } = new();
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public string Version { get; set; } = "1.0";
    }
}