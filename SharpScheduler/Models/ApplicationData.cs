using System.Collections.Generic;

namespace SharpScheduler.Models
{
    public class ApplicationData
    {
        public User? UserProfile { get; set; }
        public List<LearningTask> Tasks { get; set; } = new();
    }
}