using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{    /// <summary>
     /// Manages learning topic suggestions and provides intelligent recommendation features.
     /// Integrated with DataService for persistent storage of user suggestions.
     /// </summary>
    public class SuggestionService
    {
        private readonly DataService _dataService;
        private readonly string? _customFilePath;

        /// <summary>                                               
        /// Initializes a new instance of the SuggestionService.                                               
        /// </summary>                                           
        /// <param name="dataService">Data service for persistence operations</param>                                           
        /// <param name="customFilePath">Optional custom file path for data storage</param>
        public SuggestionService(DataService dataService, string? customFilePath = null)
        {
            _dataService = dataService;
            _customFilePath = customFilePath;
        }

        /// <summary>      
        /// Asynchronously loads suggestions from application data storage.        
        /// Returns user-managed suggestions, or sample suggestions if none exist.          
        /// </summary>      
        /// <returns>List of user suggestions or sample suggestions for new users</returns>  
        /// <exception cref="DataServiceException">Thrown when suggestion loading fails</exception>
        public async Task<List<Suggestion>> LoadSuggestionsAsync()
        {
            try
            {
                var appData = await _dataService.LoadDataAsync(_customFilePath);

                // If user has no suggestions, provide sample suggestions for better user experience
                if (appData.Suggestions == null || !appData.Suggestions.Any())
                {
                    return GetSampleSuggestions();
                }

                return appData.Suggestions;
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to load suggestions: {ex.Message}", ex);
            }
        }

        /// <summary>     
        /// Asynchronously saves suggestions to application data storage.      
        /// Updates the last modified timestamp for data tracking.     /// Educational focus: Data persistence patterns and coordinated updates across data models.     
        /// </summary>           
        /// <param name="suggestions">List of suggestions to save</param> 
        /// <exception cref="DataServiceException">Thrown when suggestion saving fails</exception>
        public async Task SaveSuggestionsAsync(List<Suggestion> suggestions)
        {
            try
            {
                var appData = await _dataService.LoadDataAsync(_customFilePath);
                appData.Suggestions = suggestions;
                appData.LastUpdated = DateTime.Now;
                await _dataService.SaveDataAsync(appData, _customFilePath);
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to save suggestions: {ex.Message}", ex);
            }
        }

        /// <summary>      
        /// Gets intelligent suggestions based on completed tasks using advanced LINQ and functional programming.     
        /// Demonstrates complex filtering, grouping, and selection algorithms with modern C# patterns.       
        /// Uses pattern matching and conditional logic to recommend relevant learning topics.       
        /// </summary>         
        /// <param name="completedTasks">Optional list of completed tasks for intelligent filtering</param>       
        /// <returns>Ranked list of learning task suggestions based on user progress</returns>
        /// <exception cref="DataServiceException">Thrown when suggestion data cannot be loaded</exception>
        public async Task<List<LearningTask>> GetSuggestionsAsync(List<LearningTask>? completedTasks = null)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var activeSuggestions = allSuggestions.Where(s => s.IsActive).ToList();

            if (completedTasks == null || !completedTasks.Any())
            {
                // Return top priority suggestions if no tasks completed
                return activeSuggestions
                    .OrderByDescending(s => s.Priority)
                    .Take(5)
                    .Select(s => s.ToLearningTask(DateTime.Today.AddDays(1)))
                    .ToList();
            }

            var completedTopics = completedTasks.Where(t => t.IsCompleted).ToList();
            var suggestions = new List<Suggestion>();

            // Analyze completed tasks and suggest relevant topics
            if (HasCompletedTopic(completedTopics, "generic", "collection"))
            {
                suggestions.AddRange(activeSuggestions.Where(s =>
                    s.MatchesKeywords("generic", "collections", "linq")));
            }

            if (HasCompletedTopic(completedTopics, "delegate", "event"))
            {
                suggestions.AddRange(activeSuggestions.Where(s =>
                    s.MatchesKeywords("delegates", "expressions", "events")));
            }

            if (HasCompletedTopic(completedTopics, "async", "task"))
            {
                suggestions.AddRange(activeSuggestions.Where(s =>
                    s.MatchesKeywords("async", "parallel", "tasks")));
            }

            if (HasCompletedTopic(completedTopics, "wpf", "binding", "mvvm"))
            {
                suggestions.AddRange(activeSuggestions.Where(s =>
                    s.MatchesKeywords("wpf", "mvvm", "xaml")));
            }

            if (HasCompletedTopic(completedTopics, "exception", "error"))
            {
                suggestions.AddRange(activeSuggestions.Where(s =>
                    s.MatchesKeywords("exceptions", "error", "testing")));
            }

            // Remove duplicates and order by priority
            var uniqueSuggestions = suggestions
                .Distinct()
                .OrderByDescending(s => s.Priority)
                .Take(8)
                .ToList();

            // If we don't have enough suggestions, add some general high-priority topics
            if (uniqueSuggestions.Count < 5)
            {
                var generalSuggestions = activeSuggestions
                    .Where(s => !uniqueSuggestions.Contains(s))
                    .OrderByDescending(s => s.Priority)
                    .Take(5 - uniqueSuggestions.Count);
                uniqueSuggestions.AddRange(generalSuggestions);
            }

            return uniqueSuggestions
                .Select(s => s.ToLearningTask(DateTime.Today.AddDays(1)))
                .ToList();
        }

        /// <summary>     
        /// Checks if any completed task contains specified keywords using LINQ and string comparison.      
        /// Demonstrates functional programming with Any() operations and case-insensitive string matching. 
        /// Used for intelligent topic progression analysis.    
        /// </summary>     
        /// <param name="completedTasks">List of completed learning tasks to analyze</param>       
        /// <param name="keywords">Keywords to search for in task titles and descriptions</param> 
        /// <returns>True if any task contains any of the specified keywords</returns>
        private static bool HasCompletedTopic(List<LearningTask> completedTasks, params string[] keywords)
        {
            return completedTasks.Any(task =>
                keywords.Any(keyword =>
                    task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    task.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>           
        /// Adds a new suggestion to the collection with auto-generated unique identifier.        
        /// Demonstrates record type mutation using 'with' expressions and GUID generation.    
        /// Updates persistent storage asynchronously after modification.       
        /// </summary>
        /// <param name="suggestion">Suggestion to add (ID will be auto-generated)</param>      
        /// <returns>The newly created suggestion with assigned ID</returns>
        /// <exception cref="DataServiceException">Thrown when suggestion cannot be saved</exception>
        public async Task<Suggestion> AddSuggestionAsync(Suggestion suggestion)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var newSuggestion = suggestion with { Id = Guid.NewGuid().ToString() };
            allSuggestions.Add(newSuggestion);
            await SaveSuggestionsAsync(allSuggestions);
            return newSuggestion;
        }

        /// <summary>   
        /// Updates an existing suggestion using record mutation patterns.     
        /// Demonstrates LINQ FindIndex for collection searching and record 'with' expressions.      
        /// Returns null if suggestion with specified ID is not found.  
        /// </summary>  
        /// <param name="id">Unique identifier of the suggestion to update</param>   
        /// <param name="updatedSuggestion">Updated suggestion data (ID will be preserved)</param>    
        /// <returns>Updated suggestion instance, or null if not found</returns> 
        /// <exception cref="DataServiceException">Thrown when suggestion cannot be saved</exception>
        public async Task<Suggestion?> UpdateSuggestionAsync(string id, Suggestion updatedSuggestion)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var index = allSuggestions.FindIndex(s => s.Id == id);

            if (index == -1)
                return null;

            var updated = updatedSuggestion with { Id = id };
            allSuggestions[index] = updated;
            await SaveSuggestionsAsync(allSuggestions);
            return updated;
        }

        /// <summary>  
        /// Permanently removes a suggestion from the data collection.      
        /// Uses LINQ RemoveAll for functional collection modification.     
        /// Returns success indicator for operation feedback.      
        /// </summary>  
        /// <param name="id">Unique identifier of the suggestion to remove</param>      
        /// <returns>True if suggestion was found and removed, false otherwise</returns>      
        /// <exception cref="DataServiceException">Thrown when changes cannot be persisted</exception>
        public async Task<bool> RemoveSuggestionAsync(string id)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var removed = allSuggestions.RemoveAll(s => s.Id == id) > 0;

            if (!removed)
                return false;

            await SaveSuggestionsAsync(allSuggestions);
            return true;
        }

        #region Modern C# Features - Tuples and Advanced Analytics

        /// <summary>
        /// Get suggestion analytics using tuple return type demonstrating modern C# value tuples.
        /// Showcases named tuple elements for improved code readability and maintainability.
        /// Uses LINQ GroupBy operations for data aggregation and analysis.
        /// </summary>
        /// <returns>Tuple containing suggestion analytics: (total count, active count, category count, most popular category)</returns>
        /// <exception cref="DataServiceException">Thrown when suggestion data cannot be loaded</exception>
        public async Task<(int total, int active, int byCategory, string mostPopularCategory)> GetSuggestionAnalyticsAsync()
        {
            var suggestions = await LoadSuggestionsAsync();
            var total = suggestions.Count;
            var active = suggestions.Count(s => s.IsActive);
            var categoryCounts = suggestions.GroupBy(s => s.Category).ToList();
            var byCategory = categoryCounts.Count;
            var mostPopularCategory = categoryCounts.Any()
                ? categoryCounts.OrderByDescending(g => g.Count()).First().Key
                : "None";

            return (total, active, byCategory, mostPopularCategory);
        }

        /// <summary>        
        /// Rank suggestions using enhanced logic with scoring system demonstrating complex algorithms.      
        /// Showcases tuple return types, LINQ operations, and weighted scoring mechanisms.        
        /// Uses functional programming patterns for analyzing user learning history and preferences.     
        /// </summary>   
        /// <param name="userTasks">User's task history for intelligent ranking analysis</param>       
        /// <returns>Ranked suggestions with calculated scores and reasoning explanations</returns>      
        /// <exception cref="DataServiceException">Thrown when suggestion data cannot be loaded</exception>
        public async Task<List<(Suggestion suggestion, double score, string reason)>> GetRankedSuggestionsAsync(List<LearningTask> userTasks)
        {
            var suggestions = await LoadSuggestionsAsync();
            var rankedSuggestions = new List<(Suggestion, double, string)>();

            foreach (var suggestion in suggestions.Where(s => s.IsActive))
            {
                var historyList = userTasks.ToList();
                var score = 0.0;
                var reasons = new List<string>();

                // Level compatibility (30% weight)
                var levelMatch = historyList.Any(h => h.Level == suggestion.Level);
                if (levelMatch)
                {
                    score += 0.3;
                    reasons.Add("Level match");
                }

                // Priority scoring (20% weight)
                var priorityScore = (6 - suggestion.Priority) * 0.04; // Convert 1-5 to 0.2-0 scale
                score += priorityScore;
                reasons.Add($"Priority {suggestion.Priority}");

                // Keyword relevance (40% weight)
                var keywordScore = 0.0;
                foreach (var keyword in suggestion.Keywords)
                {
                    if (historyList.Any(h =>
                        h.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        h.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                    {
                        keywordScore += 0.1;
                    }
                }
                score += Math.Min(keywordScore, 0.4); // Cap at 40%
                if (keywordScore > 0) reasons.Add("Keyword relevance");

                // Recency bonus (10% weight)
                var recentTasks = historyList.Where(h => h.ScheduledDate > DateTime.Now.AddDays(-7)).ToList();
                if (recentTasks.Any())
                {
                    score += 0.1;
                    reasons.Add("Recent activity");
                }

                var reasonText = string.Join(", ", reasons);
                rankedSuggestions.Add((suggestion, score, reasonText));
            }

            return rankedSuggestions.OrderByDescending(r => r.Item2).ToList();
        }

        /// <summary>       
        /// Process multiple suggestions with custom delegate and return tuple results.     
        /// Demonstrates higher-order functions (delegates), tuple decomposition, and functional processing patterns.   
        /// Uses custom processing logic via delegate parameter for flexible operation handling.      
        /// </summary>      
        /// <param name="processor">Custom processing delegate that returns success status and error message</param>
        /// <returns>Processing results tuple: (processed count, successful count, failed count, error messages)</returns>    
        /// <exception cref="DataServiceException">Thrown when suggestion data cannot be loaded</exception>
        public async Task<(int processed, int successful, int failed, List<string> errors)> ProcessSuggestionsAsync(Func<Suggestion, (bool success, string error)> processor)
        {
            var suggestions = await LoadSuggestionsAsync();
            var processed = 0;
            var successful = 0;
            var failed = 0;
            var errors = new List<string>();

            foreach (var suggestion in suggestions)
            {
                processed++;
                var (success, error) = processor(suggestion);

                if (success)
                {
                    successful++;
                }
                else
                {
                    failed++;
                    if (!string.IsNullOrEmpty(error))
                        errors.Add($"{suggestion.Title}: {error}");
                }
            }
            return (processed, successful, failed, errors);
        }

        #endregion

        /// <summary>
        /// Creates a list of sample suggestions for new users.
        /// Provides diverse learning topics across different categories and difficulty levels.
        /// </summary>
        /// <returns>List of sample suggestions</returns>
        private static List<Suggestion> GetSampleSuggestions()
        {
            return new List<Suggestion>
            {
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Learn C# Fundamentals",
                    Description = "Master the basics of C# programming including variables, data types, and control structures.",
                    Category = "Programming Basics",
                    Keywords = new List<string> { "C#", "fundamentals", "variables", "data types" },
                    Level = TopicLevel.Beginner,
                    EstimatedDuration = 20,
                    Priority = 1,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Object-Oriented Programming in C#",
                    Description = "Learn OOP concepts including classes, inheritance, polymorphism, and encapsulation.",
                    Category = "Programming Concepts",
                    Keywords = new List<string> { "OOP", "classes", "inheritance", "polymorphism" },
                    Level = TopicLevel.Intermediate,
                    EstimatedDuration = 25,
                    Priority = 1,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Collections and LINQ",
                    Description = "Master C# collections (List, Dictionary, etc.) and Language Integrated Query (LINQ).",
                    Category = "Data Structures",
                    Keywords = new List<string> { "collections", "LINQ", "list", "dictionary" },
                    Level = TopicLevel.Advanced,
                    EstimatedDuration = 15,
                    Priority = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Exception Handling",
                    Description = "Learn proper error handling techniques using try-catch blocks and custom exceptions.",
                    Category = "Error Handling",
                    Keywords = new List<string> { "exceptions", "try-catch", "error handling" },
                    Level = TopicLevel.Intermediate,
                    EstimatedDuration = 10,
                    Priority = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "File I/O and Serialization",
                    Description = "Work with files, streams, and data serialization in C# applications.",
                    Category = "File Operations",
                    Keywords = new List<string> { "file IO", "streams", "serialization", "JSON" },
                    Level = TopicLevel.Advanced,
                    EstimatedDuration = 12,
                    Priority = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Async Programming with async/await",
                    Description = "Master asynchronous programming patterns for responsive applications.",
                    Category = "Advanced Concepts",
                    Keywords = new List<string> { "async", "await", "tasks", "threading" },
                    Level = TopicLevel.Advanced,
                    EstimatedDuration = 18,
                    Priority = 3,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "WPF User Interface Design",
                    Description = "Create desktop applications with Windows Presentation Foundation (WPF).",
                    Category = "User Interface",
                    Keywords = new List<string> { "WPF", "UI", "XAML", "desktop" },
                    Level = TopicLevel.Advanced,
                    EstimatedDuration = 22,
                    Priority = 3,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                },
                new Suggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Unit Testing with NUnit",
                    Description = "Learn to write effective unit tests to ensure code quality and reliability.",
                    Category = "Testing",
                    Keywords = new List<string> { "unit testing", "NUnit", "TDD", "testing" },
                    Level = TopicLevel.Intermediate,
                    EstimatedDuration = 14,
                    Priority = 2,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            };
        }
    }
}
