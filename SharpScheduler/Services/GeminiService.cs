using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{
    /// <summary>
    /// Service for interacting with Google's Gemini AI API to generate learning suggestions.
    /// Demonstrates integration with external AI services, async HTTP operations, and JSON serialization.
    /// Educational focus: HTTP client usage, REST API integration, and error handling patterns.
    /// </summary>
    public class GeminiService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiEndpoint;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly bool _usePreviewModel;

        // API model names
        private const string PREVIEW_MODEL = "gemini-2.0-flash";
        private const string STABLE_MODEL = "gemini-2.0-flash";
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1/models/";

        /// <summary>
        /// Initializes a new instance of the GeminiService.
        /// Sets up the HttpClient with appropriate headers and configuration.
        /// </summary>
        /// <param name="usePreviewModel">Whether to use the preview model (default) or fallback to stable</param>
        public GeminiService(bool usePreviewModel = true)
        {
            _usePreviewModel = usePreviewModel;
            string modelName = usePreviewModel ? PREVIEW_MODEL : STABLE_MODEL;
            _apiEndpoint = $"{API_BASE_URL}{modelName}:generateContent";

            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60) // Set a reasonable timeout for AI generation
            };
            
            // Set common headers for all requests
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            System.Diagnostics.Debug.WriteLine($"GeminiService initialized with model: {modelName}");
            System.Diagnostics.Debug.WriteLine($"API Endpoint: {_apiEndpoint}");
        }

        /// <summary>
        /// Gets the name of the Gemini model being used.
        /// </summary>
        public string ModelName => _usePreviewModel ? PREVIEW_MODEL : STABLE_MODEL;

        /// <summary>
        /// Checks if a Gemini API key is available in the secure storage.
        /// </summary>
        /// <returns>True if a valid API key is available, otherwise false.</returns>
        public bool IsApiKeyAvailable()
        {
            try
            {
                return ApiKeyManager.HasApiKey();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking API key availability: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Attempts to switch to a fallback model if the current model fails.
        /// </summary>
        /// <returns>True if switched to a fallback model, false if already using the fallback</returns>
        public bool TryFallbackModel()
        {
            if (_usePreviewModel)
            {
                // Create a new instance with the stable model
                return true;
            }
            return false;
        }

        /// <summary>
        /// Generates AI-powered learning suggestions using Google Gemini API.
        /// Creates personalized suggestions based on the user's current tasks and existing suggestions.
        /// </summary>
        /// <param name="currentTasks">The user's current learning tasks for context</param>
        /// <param name="existingSuggestions">Existing suggestions to avoid duplicates</param>
        /// <returns>List of AI-generated suggestions</returns>
        /// <exception cref="InvalidOperationException">Thrown if API key is missing or API call fails</exception>
        public async Task<List<Suggestion>> GenerateAISuggestionsAsync(List<LearningTask> currentTasks, List<Suggestion> existingSuggestions)
        {
            if (!IsApiKeyAvailable())
            {
                throw new InvalidOperationException("API key is not configured. Please set up your Google Gemini API key first.");
            }

            try
            {
                string apiKey = ApiKeyManager.GetApiKey();
                string fullEndpoint = $"{_apiEndpoint}?key={apiKey}";

                // Prepare the request content for the Gemini API
                var requestContent = new GeminiRequest
                {
                    Contents = new[]
                    {
                        new GeminiContent
                        {
                            Role = "user",
                            Parts = new[]
                            {
                                new GeminiPart
                                {
                                    Text = GeneratePrompt(currentTasks, existingSuggestions)
                                }
                            }
                        }
                    },
                    GenerationConfig = new GeminiGenerationConfig
                    {
                        Temperature = 0.7f,
                        TopK = 40,
                        TopP = 0.95f,
                        MaxOutputTokens = 1024
                    }
                };

                // Convert request to JSON
                var requestJson = JsonSerializer.Serialize(requestContent, _jsonOptions);
                System.Diagnostics.Debug.WriteLine($"Request JSON: {requestJson}");
                
                var httpContent = new StringContent(requestJson, Encoding.UTF8, "application/json");

                // Log the request for debugging
                System.Diagnostics.Debug.WriteLine($"Sending request to Gemini API: {_apiEndpoint}");
                System.Diagnostics.Debug.WriteLine($"Using model: {ModelName}");

                // Make the API request
                var response = await _httpClient.PostAsync(fullEndpoint, httpContent);
                
                // Log the response status and headers for debugging
                System.Diagnostics.Debug.WriteLine($"Gemini API response status: {(int)response.StatusCode} {response.StatusCode}");
                foreach (var header in response.Headers)
                {
                    System.Diagnostics.Debug.WriteLine($"Response header: {header.Key}: {string.Join(", ", header.Value)}");
                }

                // If there's an error, try to get more details from the response
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error response: {errorContent}");
                    
                    // Handle specific error cases
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound) // 404
                    {
                        throw new InvalidOperationException($"The Gemini model '{ModelName}' was not found or is not available. Error details: {errorContent}");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || 
                             response.StatusCode == System.Net.HttpStatusCode.Forbidden) // 401 or 403
                    {
                        throw new InvalidOperationException("API key error: Your API key may be invalid or does not have access to this Gemini model.");
                    }
                    
                    throw new InvalidOperationException($"Gemini API error ({(int)response.StatusCode}): {errorContent}");
                }
                
                // Parse the response
                var responseContent = await response.Content.ReadFromJsonAsync<GeminiResponse>(_jsonOptions);

                if (responseContent?.Candidates == null || responseContent.Candidates.Length == 0)
                {
                    throw new InvalidOperationException("No suggestions were generated by the AI service.");
                }

                // Extract the suggestions from the AI response
                string aiResponse = responseContent.Candidates[0]?.Content?.Parts?[0]?.Text;
                if (string.IsNullOrEmpty(aiResponse))
                {
                    throw new InvalidOperationException("AI response was empty or in an unexpected format.");
                }

                // Parse the AI response into structured suggestions
                return ParseSuggestionsFromResponse(aiResponse);
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"HTTP Request Error: {ex}");
                throw new InvalidOperationException($"Failed to communicate with Gemini API: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON Error: {ex}");
                throw new InvalidOperationException($"Failed to parse API response: {ex.Message}", ex);
            }
            catch (InvalidOperationException)
            {
                // Rethrow InvalidOperationException directly
                throw;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Unexpected Error: {ex}");
                throw new InvalidOperationException($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Generates the prompt for the Gemini API based on the user's current tasks and existing suggestions.
        /// Crafts a detailed prompt that guides the AI to generate relevant learning suggestions.
        /// </summary>
        /// <param name="currentTasks">The user's current learning tasks</param>
        /// <param name="existingSuggestions">Existing suggestions to avoid duplicates</param>
        /// <returns>A structured prompt for the AI</returns>
        private string GeneratePrompt(List<LearningTask> currentTasks, List<Suggestion> existingSuggestions)
        {
            var promptBuilder = new StringBuilder();
            
            // Introduction and task description
            promptBuilder.AppendLine("You are an expert C# programming tutor helping me design a personalized learning pathway.");
            promptBuilder.AppendLine("Based on my current tasks and progress, suggest 3 new C# programming topics for me to learn next.");
            promptBuilder.AppendLine();
            
            // Include information about current tasks
            promptBuilder.AppendLine("MY CURRENT TASKS:");
            if (currentTasks != null && currentTasks.Count > 0)
            {
                foreach (var task in currentTasks.GetRange(0, Math.Min(5, currentTasks.Count)))
                {
                    string completionStatus = task.IsCompleted ? "[COMPLETED]" : "[PENDING]";
                    promptBuilder.AppendLine($"- {completionStatus} {task.Title} (Level: {task.Level}): {task.Description}");
                }
            }
            else
            {
                promptBuilder.AppendLine("I'm just getting started with C# programming and have no tasks yet.");
            }
            promptBuilder.AppendLine();
            
            // Include existing suggestions to avoid duplicates
            promptBuilder.AppendLine("ALREADY SUGGESTED TOPICS (DO NOT SUGGEST THESE AGAIN):");
            if (existingSuggestions != null && existingSuggestions.Count > 0)
            {
                foreach (var suggestion in existingSuggestions.GetRange(0, Math.Min(5, existingSuggestions.Count)))
                {
                    promptBuilder.AppendLine($"- {suggestion.Title}: {suggestion.Description}");
                }
            }
            else
            {
                promptBuilder.AppendLine("No existing suggestions.");
            }
            promptBuilder.AppendLine();
            
            // Formatting instructions
            promptBuilder.AppendLine("FOR EACH SUGGESTION, PROVIDE THE FOLLOWING IN JSON FORMAT:");
            promptBuilder.AppendLine(@"{
  ""suggestions"": [
    {
      ""title"": ""Topic Title"",
      ""description"": ""Detailed description of the topic"",
      ""category"": ""Topic Category"",
      ""level"": ""Intermediate"",
      ""priority"": 3,
      ""keywords"": [""keyword1"", ""keyword2"", ""keyword3""],
      ""prerequisites"": ""Knowledge of basic C# syntax and object-oriented programming concepts""
    },
    // 2 more suggestions with the same format
  ]
}");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("IMPORTANT GUIDELINES:");
            promptBuilder.AppendLine("1. Focus on modern C# features and practical applications");
            promptBuilder.AppendLine("2. Each suggestion should build upon the others in a logical progression");
            promptBuilder.AppendLine("3. Level should be one of: Beginner, Intermediate, Advanced, Expert");
            promptBuilder.AppendLine("4. Priority should be a number from 1 (lowest) to 5 (highest)");
            promptBuilder.AppendLine("5. Only respond with the valid JSON, no additional text");
            
            return promptBuilder.ToString();
        }

        /// <summary>
        /// Parses the AI response to extract structured suggestions.
        /// Uses JSON parsing techniques to convert the AI's text response to Suggestion objects.
        /// </summary>
        /// <param name="aiResponse">Raw text response from the Gemini API</param>
        /// <returns>List of parsed Suggestion objects</returns>
        /// <exception cref="InvalidOperationException">Thrown if parsing fails</exception>
        private List<Suggestion> ParseSuggestionsFromResponse(string aiResponse)
        {
            try
            {
                // Extract JSON content from the response (in case there's any other text)
                int jsonStart = aiResponse.IndexOf('{');
                int jsonEnd = aiResponse.LastIndexOf('}') + 1;
                
                if (jsonStart == -1 || jsonEnd == 0 || jsonEnd <= jsonStart)
                {
                    throw new InvalidOperationException("Could not find valid JSON in the AI response.");
                }
                
                string jsonContent = aiResponse.Substring(jsonStart, jsonEnd - jsonStart);
                System.Diagnostics.Debug.WriteLine($"Extracted JSON: {jsonContent}");
                
                // Parse the JSON response
                var responseObject = JsonSerializer.Deserialize<GeminiSuggestionResponse>(jsonContent, _jsonOptions);
                
                if (responseObject?.Suggestions == null || responseObject.Suggestions.Count == 0)
                {
                    throw new InvalidOperationException("No suggestions found in the AI response.");
                }
                
                // Convert to application's Suggestion model
                var result = new List<Suggestion>();
                foreach (var aiSuggestion in responseObject.Suggestions)
                {
                    // Parse level from string to enum
                    TopicLevel level = ParseTopicLevel(aiSuggestion.Level);
                    
                    // Create keywords list
                    var keywordsList = aiSuggestion.Keywords ?? new List<string>();
                    
                    // Create prerequisites list - convert string to List<string>
                    var prerequisitesList = new List<string>();
                    if (!string.IsNullOrEmpty(aiSuggestion.Prerequisites))
                    {
                        prerequisitesList.Add(aiSuggestion.Prerequisites);
                    }
                    
                    // Create and add the suggestion
                    var suggestion = new Suggestion
                    {
                        Id = Guid.NewGuid().ToString(), // Will be overwritten when saved
                        Title = aiSuggestion.Title,
                        Description = aiSuggestion.Description,
                        Category = aiSuggestion.Category ?? "AI Generated",
                        Level = level,
                        Priority = Math.Clamp(aiSuggestion.Priority, 1, 5), // Ensure priority is within bounds
                        Keywords = keywordsList,
                        Prerequisites = prerequisitesList,
                        IsActive = true,
                        EstimatedDuration = 60 // Default to 60 minutes
                    };
                    
                    result.Add(suggestion);
                }
                
                return result;
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON parsing error: {ex.Message}");
                throw new InvalidOperationException($"Failed to parse suggestions from AI response: {ex.Message}", ex);
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                System.Diagnostics.Debug.WriteLine($"Error processing AI response: {ex}");
                throw new InvalidOperationException($"Error processing AI response: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Parses a string representation of a topic level to the corresponding enum value.
        /// Uses string comparison and enum parsing techniques with fallback to default value.
        /// </summary>
        /// <param name="levelString">String representation of the topic level</param>
        /// <returns>The corresponding TopicLevel enum value</returns>
        private TopicLevel ParseTopicLevel(string levelString)
        {
            if (string.IsNullOrEmpty(levelString))
            {
                return TopicLevel.Intermediate; // Default
            }
            
            return levelString.Trim().ToLower() switch
            {
                "beginner" => TopicLevel.Beginner,
                "intermediate" => TopicLevel.Intermediate,
                "advanced" => TopicLevel.Advanced,
                "expert" => TopicLevel.Expert,
                "master" => TopicLevel.Master,
                _ => TopicLevel.Intermediate // Default if not recognized
            };
        }

        /// <summary>
        /// Disposes of the HttpClient when the service is disposed.
        /// Implements IDisposable pattern for proper resource cleanup.
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        #region Gemini API DTOs

        // Data Transfer Objects for the Gemini API

        private class GeminiRequest
        {
            [JsonPropertyName("contents")]
            public GeminiContent[] Contents { get; set; }

            [JsonPropertyName("generationConfig")]
            public GeminiGenerationConfig GenerationConfig { get; set; }
        }

        private class GeminiContent
        {
            [JsonPropertyName("role")]
            public string Role { get; set; }

            [JsonPropertyName("parts")]
            public GeminiPart[] Parts { get; set; }
        }

        private class GeminiPart
        {
            [JsonPropertyName("text")]
            public string Text { get; set; }
        }

        private class GeminiGenerationConfig
        {
            [JsonPropertyName("temperature")]
            public float Temperature { get; set; }

            [JsonPropertyName("topK")]
            public int TopK { get; set; }

            [JsonPropertyName("topP")]
            public float TopP { get; set; }

            [JsonPropertyName("maxOutputTokens")]
            public int MaxOutputTokens { get; set; }
        }

        private class GeminiResponse
        {
            [JsonPropertyName("candidates")]
            public GeminiCandidate[] Candidates { get; set; }

            [JsonPropertyName("promptFeedback")]
            public GeminiPromptFeedback PromptFeedback { get; set; }
        }

        private class GeminiPromptFeedback
        {
            [JsonPropertyName("blockReason")]
            public string BlockReason { get; set; }

            [JsonPropertyName("safetyRatings")]
            public GeminiSafetyRating[] SafetyRatings { get; set; }
        }

        private class GeminiSafetyRating
        {
            [JsonPropertyName("category")]
            public string Category { get; set; }

            [JsonPropertyName("probability")]
            public string Probability { get; set; }
        }

        private class GeminiCandidate
        {
            [JsonPropertyName("content")]
            public GeminiContent Content { get; set; }

            [JsonPropertyName("finishReason")]
            public string FinishReason { get; set; }
        }

        private class GeminiSuggestionResponse
        {
            [JsonPropertyName("suggestions")]
            public List<GeminiSuggestion> Suggestions { get; set; }
        }

        private class GeminiSuggestion
        {
            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("description")]
            public string Description { get; set; }

            [JsonPropertyName("category")]
            public string Category { get; set; }

            [JsonPropertyName("level")]
            public string Level { get; set; }

            [JsonPropertyName("priority")]
            public int Priority { get; set; } = 3;

            [JsonPropertyName("keywords")]
            public List<string> Keywords { get; set; }

            [JsonPropertyName("prerequisites")]
            public string Prerequisites { get; set; }
        }

        #endregion
    }
}