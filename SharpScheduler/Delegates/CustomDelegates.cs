using System;
using SharpScheduler.Models;

namespace SharpScheduler.Delegates
{
    /// <summary>
    /// Custom delegates for advanced task processing and filtering
    /// Demonstrates explicit delegate usage beyond built-in event handlers
    /// </summary>
    /// 
    /// <summary>
    /// Delegate for filtering tasks based on custom criteria
    /// </summary>
    /// <param name="task">The task to evaluate</param>
    /// <returns>True if the task matches the filter criteria</returns>
    public delegate bool TaskFilter(LearningTask task);

    /// <summary>
    /// Delegate for processing tasks with custom logic
    /// </summary>
    /// <param name="task">The task to process</param>
    /// <returns>A tuple containing processing results</returns>
    public delegate (bool success, string message, DateTime processedAt) TaskProcessor(LearningTask task);

    /// <summary>
    /// Delegate for task completion notification with detailed information
    /// </summary>
    /// <param name="task">The completed task</param>
    /// <param name="completionTime">When the task was completed</param>
    /// <param name="notes">Additional completion notes</param>
    public delegate void TaskCompletedHandler(LearningTask task, DateTime completionTime, string notes);

    /// <summary>
    /// Delegate for calculating task statistics
    /// </summary>
    /// <param name="tasks">Collection of tasks to analyze</param>
    /// <returns>Statistics tuple with completed, total, and percentage</returns>
    public delegate (int completed, int total, double percentage) StatisticsCalculator(IEnumerable<LearningTask> tasks);

    /// <summary>
    /// Delegate for suggestion ranking based on user preferences
    /// </summary>
    /// <param name="suggestion">The suggestion to rank</param>
    /// <param name="userHistory">User's task completion history</param>
    /// <returns>Ranking score and recommendation reason</returns>
    public delegate (double score, string reason) SuggestionRanker(Suggestion suggestion, IEnumerable<LearningTask> userHistory);

    /// <summary>
    /// Delegate for progress tracking notifications
    /// </summary>
    /// <param name="completedTasks">Number of completed tasks</param>
    /// <param name="totalTasks">Total number of tasks</param>
    /// <param name="weeklyGoal">Weekly completion goal</param>
    /// <returns>Progress message and achievement status</returns>
    public delegate (string message, bool goalAchieved) ProgressTracker(int completedTasks, int totalTasks, int weeklyGoal);
}
