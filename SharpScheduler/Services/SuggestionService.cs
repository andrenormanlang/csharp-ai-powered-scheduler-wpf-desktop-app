using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{    /// <summary>
     /// Service that manages learning topic suggestions integrated with application data
     /// </summary>
    public class SuggestionService
    {
        private readonly DataService _dataService;
        private readonly string? _customFilePath;
        private readonly string _suggestionsLibraryPath;

        public SuggestionService(DataService dataService, string? customFilePath = null)
        {
            _dataService = dataService;
            _customFilePath = customFilePath;

            // Default to suggestions-library.json in the application directory
            var appDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "";
            _suggestionsLibraryPath = Path.Combine(appDir, "suggestions-library.json");

            // If running in development, check for suggestions-library.json in project root
            var projectRoot = Path.Combine(appDir, "..", "..", "..", "..", "suggestions-library.json");
            if (File.Exists(projectRoot))
            {
                _suggestionsLibraryPath = Path.GetFullPath(projectRoot);
            }
        }        /// <summary>
                 /// Loads suggestions from application data only (does not auto-import from external library)
                 /// </summary>
        public async Task<List<Suggestion>> LoadSuggestionsAsync()
        {
            try
            {
                var appData = await _dataService.LoadDataAsync(_customFilePath);                // Return only the suggestions that exist in the application data
                // Don't auto-load from external library to ensure app starts with empty list
                return appData.Suggestions;
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to load suggestions: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Attempts to load suggestions from external library file
        /// </summary>
        private async Task<(bool Success, List<Suggestion> Suggestions)> TryLoadSuggestionsFromLibraryAsync()
        {
            try
            {
                if (!File.Exists(_suggestionsLibraryPath))
                {
                    return (false, new List<Suggestion>());
                }

                var jsonContent = await File.ReadAllTextAsync(_suggestionsLibraryPath);
                var libraryData = JsonSerializer.Deserialize<SuggestionsLibrary>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (libraryData?.Suggestions == null)
                {
                    return (false, new List<Suggestion>());
                }

                return (true, libraryData.Suggestions);
            }
            catch (Exception)
            {
                // If loading from external library fails, return empty list
                // This ensures the application continues to work even without external suggestions
                return (false, new List<Suggestion>());
            }
        }

        /// <summary>
        /// Saves suggestions back to application data
        /// </summary>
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
        }        /// <summary>
                 /// Gets intelligent suggestions based on completed tasks
                 /// </summary>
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
        /// Checks if any completed task contains specified keywords
        /// </summary>
        private static bool HasCompletedTopic(List<LearningTask> completedTasks, params string[] keywords)
        {
            return completedTasks.Any(task =>
                keywords.Any(keyword =>
                    task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    task.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
        }        /// <summary>
                 /// Gets a random suggestion for motivation
                 /// </summary>
        public async Task<LearningTask?> GetRandomSuggestionAsync()
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var activeSuggestions = allSuggestions.Where(s => s.IsActive).ToList();

            if (!activeSuggestions.Any())
            {
                // Return null if no suggestions are available
                return null;
            }

            var random = new Random();
            var index = random.Next(activeSuggestions.Count);
            return activeSuggestions[index].ToLearningTask(DateTime.Today.AddDays(1));
        }

        // CRUD Operations

        /// <summary>
        /// Gets all active suggestions
        /// </summary>
        public async Task<List<Suggestion>> GetAllSuggestionsAsync()
        {
            var allSuggestions = await LoadSuggestionsAsync();
            return allSuggestions.Where(s => s.IsActive).ToList();
        }

        /// <summary>
        /// Gets suggestions by category
        /// </summary>
        public async Task<List<Suggestion>> GetSuggestionsByCategoryAsync(string category)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            return allSuggestions
                .Where(s => s.IsActive && s.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Searches suggestions by keywords
        /// </summary>
        public async Task<List<Suggestion>> SearchSuggestionsAsync(params string[] keywords)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            return allSuggestions
                .Where(s => s.IsActive && s.MatchesKeywords(keywords))
                .OrderByDescending(s => s.Priority)
                .ToList();
        }

        /// <summary>
        /// Adds a new suggestion
        /// </summary>
        public async Task<Suggestion> AddSuggestionAsync(Suggestion suggestion)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var newSuggestion = suggestion with { Id = Guid.NewGuid().ToString() };
            allSuggestions.Add(newSuggestion);
            await SaveSuggestionsAsync(allSuggestions);
            return newSuggestion;
        }

        /// <summary>
        /// Updates an existing suggestion
        /// </summary>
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
        /// Soft deletes a suggestion (sets IsActive to false)
        /// </summary>
        public async Task<bool> DeleteSuggestionAsync(string id)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var index = allSuggestions.FindIndex(s => s.Id == id);

            if (index == -1)
                return false;

            var updated = allSuggestions[index] with { IsActive = false };
            allSuggestions[index] = updated;
            await SaveSuggestionsAsync(allSuggestions);
            return true;
        }

        /// <summary>
        /// Permanently removes a suggestion from the data
        /// </summary>
        public async Task<bool> RemoveSuggestionAsync(string id)
        {
            var allSuggestions = await LoadSuggestionsAsync();
            var removed = allSuggestions.RemoveAll(s => s.Id == id) > 0;

            if (!removed)
                return false;

            await SaveSuggestionsAsync(allSuggestions);
            return true;
        }

        /// <summary>
        /// Gets all available categories
        /// </summary>
        public async Task<List<string>> GetCategoriesAsync()
        {
            var allSuggestions = await LoadSuggestionsAsync();
            return allSuggestions
                .Where(s => s.IsActive)
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        /// <summary>
        /// Exports suggestions to a JSON file
        /// </summary>
        public async Task ExportSuggestionsAsync(string filePath)
        {
            try
            {
                var allSuggestions = await LoadSuggestionsAsync();
                var library = new SuggestionsLibrary
                {
                    Version = "1.0",
                    Description = "Exported suggestion library from SharpScheduler",
                    LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Suggestions = allSuggestions
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var jsonContent = JsonSerializer.Serialize(library, options);
                await File.WriteAllTextAsync(filePath, jsonContent);
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to export suggestions: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Imports suggestions from a JSON file
        /// </summary>
        public async Task ImportSuggestionsAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Import file not found: {filePath}");
                }

                var jsonContent = await File.ReadAllTextAsync(filePath);
                var library = JsonSerializer.Deserialize<SuggestionsLibrary>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (library?.Suggestions == null || !library.Suggestions.Any())
                {
                    throw new InvalidOperationException("Import file contains no valid suggestions");
                }

                // Load existing suggestions
                var existingSuggestions = await LoadSuggestionsAsync();
                var existingIds = existingSuggestions.Select(s => s.Id).ToHashSet();

                // Add new suggestions (skip duplicates)
                var newSuggestions = library.Suggestions
                    .Where(s => !existingIds.Contains(s.Id))
                    .ToList();

                if (newSuggestions.Any())
                {
                    existingSuggestions.AddRange(newSuggestions);
                    await SaveSuggestionsAsync(existingSuggestions);
                }
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to import suggestions: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Model for external suggestions library JSON file
    /// </summary>
    public class SuggestionsLibrary
    {
        public string Version { get; set; } = "1.0";
        public string Description { get; set; } = "";
        public string LastUpdated { get; set; } = "";
        public List<Suggestion> Suggestions { get; set; } = new();
    }
}
