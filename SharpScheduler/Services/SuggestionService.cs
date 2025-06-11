using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{    /// <summary>
     /// Manages learning topic suggestions and provides intelligent recommendation features.
     /// Integrated with DataService for persistent storage of user suggestions.
     /// </summary>
    public class SuggestionService : IDisposable
    {
        private readonly DataService _dataService;
        private readonly string? _customFilePath;
        private object? _geminiService; // Non-readonly to allow reassignment for fallback
        private bool _hasAttemptedFallbackModel = false;

        /// <summary>                                               
        /// Initializes a new instance of the SuggestionService.                                               
        /// </summary>                                           
        /// <param name="dataService">Data service for persistence operations</param>                                           
        /// <param name="customFilePath">Optional custom file path for data storage</param>
        public SuggestionService(DataService dataService, string? customFilePath = null)
        {
            _dataService = dataService;
            _customFilePath = customFilePath;
            InitializeGeminiService(true); // Try to use preview model first
        }

        /// <summary>
        /// Creates a GeminiService instance using reflection with the specified model preference.
        /// This allows for dynamic creation and fallback mechanisms.
        /// </summary>
        /// <param name="usePreviewModel">Whether to use the preview model (true) or stable model (false)</param>
        /// <returns>True if the service was successfully created, false otherwise</returns>
        private bool InitializeGeminiService(bool usePreviewModel)
        {
            try
            {
                // Try to create GeminiService using reflection to avoid compile-time dependency
                var geminiServiceType = typeof(SuggestionService).Assembly.GetType("SharpScheduler.Services.GeminiService");
                if (geminiServiceType != null)
                {
                    // Get constructor that takes a boolean parameter
                    var constructor = geminiServiceType.GetConstructor(new[] { typeof(bool) });
                    if (constructor != null)
                    {
                        // Create a new instance using the boolean constructor
                        _geminiService = constructor.Invoke(new object[] { usePreviewModel });
                        System.Diagnostics.Debug.WriteLine($"GeminiService successfully instantiated via reflection with usePreviewModel={usePreviewModel}");
                        return true;
                    }
                    else
                    {
                        // Fallback to parameterless constructor if available
                        _geminiService = Activator.CreateInstance(geminiServiceType);
                        System.Diagnostics.Debug.WriteLine("GeminiService successfully instantiated via reflection with default constructor");
                        return true;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("GeminiService type not found in assembly");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to instantiate GeminiService: {ex.Message}");
                _geminiService = null; // Gracefully handle if GeminiService can't be instantiated
                return false;
            }
        }

        /// <summary>      
        /// Asynchronously loads suggestions from application data storage.        
        /// Returns user-managed suggestions.          
        /// </summary>      
        /// <returns>List of user suggestions</returns>  
        /// <exception cref="DataServiceException">Thrown when suggestion loading fails</exception>
        public async Task<List<Suggestion>> LoadSuggestionsAsync(string? customPath = null)
        {
            try
            {
                var appData = await _dataService.LoadDataAsync(customPath);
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
        /// <param name="customPath">Optional custom file path for this operation</param>
        /// <exception cref="DataServiceException">Thrown when suggestion saving fails</exception>
        public async Task SaveSuggestionsAsync(List<Suggestion> suggestions, string? customPath = null)
        {
            try
            {
                var filePath = customPath ?? _customFilePath;
                var appData = await _dataService.LoadDataAsync(filePath);
                appData.Suggestions = suggestions;
                appData.LastUpdated = DateTime.Now;
                await _dataService.SaveDataAsync(appData, filePath);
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
        /// <param name="customPath">Optional custom file path for this operation</param>
        /// <returns>The newly created suggestion with assigned ID</returns>
        /// <exception cref="DataServiceException">Thrown when suggestion cannot be saved</exception>
        public async Task<Suggestion> AddSuggestionAsync(Suggestion suggestion, string? customPath = null)
        {
            var allSuggestions = await LoadSuggestionsAsync(customPath);
            var newSuggestion = suggestion with { Id = Guid.NewGuid().ToString() };
            allSuggestions.Add(newSuggestion);
            await SaveSuggestionsAsync(allSuggestions, customPath);
            return newSuggestion;
        }

        /// <summary>   
        /// Updates an existing suggestion using record mutation patterns.     
        /// Demonstrates LINQ FindIndex for collection searching and record 'with' expressions.      
        /// Returns null if suggestion with specified ID is not found.  
        /// </summary>  
        /// <param name="id">Unique identifier of the suggestion to update</param>   
        /// <param name="updatedSuggestion">Updated suggestion data (ID will be preserved)</param>    
        /// <param name="customPath">Optional custom file path for this operation</param>
        /// <returns>Updated suggestion instance, or null if not found</returns> 
        /// <exception cref="DataServiceException">Thrown when suggestion cannot be saved</exception>
        public async Task<Suggestion?> UpdateSuggestionAsync(string id, Suggestion updatedSuggestion, string? customPath = null)
        {
            var allSuggestions = await LoadSuggestionsAsync(customPath);
            var index = allSuggestions.FindIndex(s => s.Id == id);

            if (index == -1)
                return null;

            var updated = updatedSuggestion with { Id = id };
            allSuggestions[index] = updated;
            await SaveSuggestionsAsync(allSuggestions, customPath);
            return updated;
        }

        /// <summary>  
        /// Permanently removes a suggestion from the data collection.      
        /// Uses LINQ RemoveAll for functional collection modification.     
        /// Returns success indicator for operation feedback.      
        /// </summary>  
        /// <param name="id">Unique identifier of the suggestion to remove</param>      
        /// <param name="customPath">Optional custom file path for this operation</param>
        /// <returns>True if suggestion was found and removed, false otherwise</returns>      
        /// <exception cref="DataServiceException">Thrown when changes cannot be persisted</exception>
        public async Task<bool> RemoveSuggestionAsync(string id, string? customPath = null)
        {
            var allSuggestions = await LoadSuggestionsAsync(customPath);
            var removed = allSuggestions.RemoveAll(s => s.Id == id) > 0;

            if (!removed)
                return false;

            await SaveSuggestionsAsync(allSuggestions, customPath);
            return true;
        }

        #region Modern C# Features - Tuples and Advanced Analytics

        /// <summary>
        /// Get suggestion analytics using tuple return type demonstrating modern C# value tuples.
        /// Showcases named tuple elements for improved code readability and maintainability.
        /// Uses LINQ GroupBy operations for data aggregation and analysis.
        /// </summary>
        /// <param name="customPath">Optional custom file path for this operation</param>
        /// <returns>Tuple containing suggestion analytics: (total count, active count, category count, most popular category)</returns>
        /// <exception cref="DataServiceException">Thrown when suggestion data cannot be loaded</exception>
        public async Task<(int total, int active, int byCategory, string mostPopularCategory)> GetSuggestionAnalyticsAsync(string? customPath = null)
        {
            var suggestions = await LoadSuggestionsAsync(customPath);
            var total = suggestions.Count;
            var active = suggestions.Count(s => s.IsActive);
            var categoryCounts = suggestions.GroupBy(s => s.Category).ToList();
            var byCategory = categoryCounts.Count;
            var mostPopularCategory = categoryCounts.Any()
                ? categoryCounts.OrderByDescending(g => g.Count()).First().Key
                : "None";

            return (total, active, byCategory, mostPopularCategory);
        }

        #endregion

        /// <summary>
        /// Checks if the GeminiService API key is configured and available
        /// </summary>
        /// <returns>True if the API key is available and valid</returns>
        public bool IsGeminiApiKeyConfigured()
        {
            if (_geminiService == null)
                return false;

            try
            {
                var geminiType = _geminiService.GetType();
                var isApiKeyAvailableMethod = geminiType.GetMethod("IsApiKeyAvailable");

                if (isApiKeyAvailableMethod != null)
                {
                    return (bool)isApiKeyAvailableMethod.Invoke(_geminiService, null)!;
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the name of the Gemini model currently being used
        /// </summary>
        /// <returns>The model name or "Unknown" if not available</returns>
        public string GetGeminiModelName()
        {
            if (_geminiService == null)
                return "Not Available";

            try
            {
                var geminiType = _geminiService.GetType();
                var modelNameProperty = geminiType.GetProperty("ModelName");

                if (modelNameProperty != null)
                {
                    return (string)modelNameProperty.GetValue(_geminiService)!;
                }
                
                return "Unknown";
            }
            catch
            {
                return "Error";
            }
        }

        /// <summary>
        /// Attempts to switch to a fallback Gemini model if available
        /// </summary>
        /// <returns>True if successfully switched to a fallback model</returns>
        private bool TryWithFallbackModel()
        {
            if (_hasAttemptedFallbackModel || _geminiService == null)
                return false;

            try
            {
                // First try using the TryFallbackModel method if available
                var geminiType = _geminiService.GetType();
                var tryFallbackMethod = geminiType.GetMethod("TryFallbackModel");

                if (tryFallbackMethod != null)
                {
                    var canFallback = (bool)tryFallbackMethod.Invoke(_geminiService, null)!;
                    if (canFallback)
                    {
                        // If service reports it can fallback internally, that's great
                        _hasAttemptedFallbackModel = true;
                        return true;
                    }
                }

                // Otherwise, try to create a new instance with stable model
                bool success = InitializeGeminiService(false);
                if (success)
                {
                    _hasAttemptedFallbackModel = true;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error while trying to switch to fallback model: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Generates AI-powered learning suggestions using Google Gemini API.
        /// Creates personalized suggestions based on user's current tasks and learning progress.
        /// Demonstrates integration of AI services with existing business logic.
        /// </summary>
        /// <param name="currentTasks">User's current learning tasks for context</param>
        /// <param name="customPath">Optional custom file path for data operations</param>
        /// <returns>List of 3 AI-generated suggestions</returns>
        /// <exception cref="InvalidOperationException">Thrown when AI generation fails</exception>
        public async Task<List<Suggestion>> GenerateAISuggestionsAsync(List<LearningTask> currentTasks, string? customPath = null)
        {
            try
            {
                // Check if GeminiService is available
                if (_geminiService == null)
                {
                    System.Diagnostics.Debug.WriteLine("GeminiService is null - AI functionality not available");
                    throw new InvalidOperationException("AI suggestion generation is not available. The Gemini API service could not be initialized.");
                }

                // Additional check: verify API key is available
                if (!IsGeminiApiKeyConfigured())
                {
                    System.Diagnostics.Debug.WriteLine("API key is not properly configured");
                    throw new InvalidOperationException("Gemini API key is not configured or is invalid. Please configure a valid Google API key with access to the Gemini API.");
                }

                // Load existing suggestions to avoid duplicates
                var existingSuggestions = await LoadSuggestionsAsync(customPath);

                // Log the model we're using
                System.Diagnostics.Debug.WriteLine($"Using Gemini model: {GetGeminiModelName()}");

                // Generate AI suggestions using Gemini via reflection
                var generateMethod = _geminiService.GetType().GetMethod("GenerateAISuggestionsAsync");

                if (generateMethod == null)
                {
                    System.Diagnostics.Debug.WriteLine("GenerateAISuggestionsAsync method not found on GeminiService");
                    throw new InvalidOperationException("The Gemini service appears to be incompatible. Method not found.");
                }

                try
                {
                    // Try to generate suggestions
                    var task = (Task<List<Suggestion>>)generateMethod.Invoke(_geminiService, new object[] { currentTasks, existingSuggestions })!;
                    var aiSuggestions = await task;

                    // Add generated suggestions to the data store
                    var addedSuggestions = new List<Suggestion>();
                    foreach (var suggestion in aiSuggestions)
                    {
                        var addedSuggestion = await AddSuggestionAsync(suggestion, customPath);
                        addedSuggestions.Add(addedSuggestion);
                    }

                    return addedSuggestions;
                }
                catch (Exception ex) when (!_hasAttemptedFallbackModel)
                {
                    // If we haven't tried fallback yet and got an error, try using the stable model
                    System.Diagnostics.Debug.WriteLine($"Error with primary model: {ex.Message}. Trying fallback model...");
                    
                    if (TryWithFallbackModel())
                    {
                        System.Diagnostics.Debug.WriteLine($"Successfully switched to fallback model: {GetGeminiModelName()}");
                        // Recursively call this method now that we've switched models
                        return await GenerateAISuggestionsAsync(currentTasks, customPath);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Couldn't switch to fallback model");
                        throw new InvalidOperationException(
                            "Failed to generate AI suggestions with current model, and fallback model is not available. " +
                            "Please verify your API key has access to Gemini models.", ex);
                    }
                }
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                // Unwrap the inner exception from reflection calls
                System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                throw new InvalidOperationException($"Failed to generate AI suggestions: {ex.InnerException.Message}", ex.InnerException);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GenerateAISuggestionsAsync failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to generate AI suggestions: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Disposes of resources used by the SuggestionService.
        /// Ensures proper cleanup of the GeminiService and its HTTP client.
        /// </summary>
        public void Dispose()
        {
            if (_geminiService is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
