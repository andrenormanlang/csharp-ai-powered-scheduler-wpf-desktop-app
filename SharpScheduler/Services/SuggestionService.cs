using System;
using System.Collections.Generic;
using System.Linq;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{
    /// <summary>
    /// Static service that provides advanced topic suggestions based on completed tasks
    /// </summary>
    public static class SuggestionService
    {
        private static readonly List<LearningTask> _advancedTopics = new()
        {
            new("Advanced LINQ Operators", "Master complex LINQ operations like GroupJoin, Zip, and SelectMany for sophisticated data transformations.", DateTime.Today, TopicLevel.Advanced),
            new("Custom Generic Constraints", "Learn how to create generic classes and methods with advanced constraints using where clauses.", DateTime.Today, TopicLevel.Advanced),
            new("Parallel LINQ (PLINQ)", "Understand parallel execution of LINQ queries for performance optimization in multi-core systems.", DateTime.Today, TopicLevel.Advanced),
            new("Advanced Delegate Patterns", "Explore func, action, predicate delegates and their applications in functional programming.", DateTime.Today, TopicLevel.Advanced),
            new("Expression Trees", "Learn to build and manipulate expression trees for dynamic query generation and meta-programming.", DateTime.Today, TopicLevel.Advanced),
            new("Custom Attributes & Reflection", "Create custom attributes and use reflection for runtime type inspection and dynamic programming.", DateTime.Today, TopicLevel.Advanced),
            new("Memory Management & Spans", "Master Span<T>, Memory<T>, and advanced memory management techniques for high-performance applications.", DateTime.Today, TopicLevel.Advanced),
            new("Advanced Async Patterns", "Learn about ValueTask, IAsyncEnumerable, channels, and advanced asynchronous programming patterns.", DateTime.Today, TopicLevel.Advanced),
            new("Source Generators", "Understand and implement C# source generators for compile-time code generation.", DateTime.Today, TopicLevel.Advanced),
            new("Advanced Collections", "Master ConcurrentDictionary, BlockingCollection, and custom collection implementations.", DateTime.Today, TopicLevel.Advanced),
            new("Dependency Injection Patterns", "Learn advanced DI patterns, service lifetimes, and IoC container implementation.", DateTime.Today, TopicLevel.Advanced),
            new("Performance Profiling", "Use profiling tools to identify bottlenecks and optimize application performance.", DateTime.Today, TopicLevel.Advanced),
            new("Advanced Exception Handling", "Implement sophisticated error handling strategies with custom exceptions and recovery patterns.", DateTime.Today, TopicLevel.Advanced),
            new("Interop and P/Invoke", "Learn to call native libraries and interact with unmanaged code safely.", DateTime.Today, TopicLevel.Advanced),
            new("Advanced WPF Binding", "Master advanced data binding scenarios, custom binding sources, and binding performance optimization.", DateTime.Today, TopicLevel.Advanced),
            new("WPF Custom Controls", "Create sophisticated custom controls with dependency properties and custom rendering.", DateTime.Today, TopicLevel.Advanced),
            new("MVVM Advanced Patterns", "Implement advanced MVVM patterns with commanding, validation, and complex view models.", DateTime.Today, TopicLevel.Advanced),
            new("Unit Testing Strategies", "Master advanced testing patterns including mocking, integration testing, and TDD.", DateTime.Today, TopicLevel.Advanced),
            new("Design Pattern Implementation", "Implement complex design patterns like Command, Strategy, Observer, and Decorator.", DateTime.Today, TopicLevel.Advanced),
            new("API Design Best Practices", "Learn to design clean, maintainable APIs with proper versioning and documentation.", DateTime.Today, TopicLevel.Advanced)
        };

        /// <summary>
        /// Gets suggestions for advanced topics based on completed tasks
        /// </summary>
        /// <param name="completedTasks">List of completed learning tasks</param>
        /// <returns>List of suggested advanced learning tasks</returns>
        public static List<LearningTask> GetSuggestions(List<LearningTask> completedTasks)
        {
            if (completedTasks == null || !completedTasks.Any())
            {
                // Return basic suggestions if no tasks completed
                return _advancedTopics.Take(5).ToList();
            }

            var completedTopics = completedTasks.Where(t => t.IsCompleted).ToList();
            var suggestions = new List<LearningTask>();

            // Analyze completed tasks and suggest relevant advanced topics
            if (HasCompletedTopic(completedTopics, "generic", "collection"))
            {
                suggestions.AddRange(_advancedTopics.Where(t => 
                    t.Title.Contains("Generic") || t.Title.Contains("Collections") || t.Title.Contains("LINQ")));
            }

            if (HasCompletedTopic(completedTopics, "delegate", "event"))
            {
                suggestions.AddRange(_advancedTopics.Where(t => 
                    t.Title.Contains("Delegate") || t.Title.Contains("Expression")));
            }

            if (HasCompletedTopic(completedTopics, "async", "task"))
            {
                suggestions.AddRange(_advancedTopics.Where(t => 
                    t.Title.Contains("Async") || t.Title.Contains("Parallel")));
            }

            if (HasCompletedTopic(completedTopics, "wpf", "binding", "mvvm"))
            {
                suggestions.AddRange(_advancedTopics.Where(t => 
                    t.Title.Contains("WPF") || t.Title.Contains("MVVM")));
            }

            if (HasCompletedTopic(completedTopics, "exception", "error"))
            {
                suggestions.AddRange(_advancedTopics.Where(t => 
                    t.Title.Contains("Exception") || t.Title.Contains("Performance")));
            }

            // Remove duplicates and limit to reasonable number
            var uniqueSuggestions = suggestions.Distinct().Take(8).ToList();

            // If we don't have enough suggestions, add some general advanced topics
            if (uniqueSuggestions.Count < 5)
            {
                var generalSuggestions = _advancedTopics
                    .Where(t => !uniqueSuggestions.Contains(t))
                    .Take(5 - uniqueSuggestions.Count);
                uniqueSuggestions.AddRange(generalSuggestions);
            }

            return uniqueSuggestions;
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
        }

        /// <summary>
        /// Gets a random suggestion for motivation
        /// </summary>
        /// <returns>A random advanced learning task</returns>
        public static LearningTask GetRandomSuggestion()
        {
            var random = new Random();
            var index = random.Next(_advancedTopics.Count);
            return _advancedTopics[index];
        }
    }
}
