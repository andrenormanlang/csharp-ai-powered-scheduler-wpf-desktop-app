using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SharpScheduler.Models;

namespace SharpScheduler.Views
{
    /// <summary>
    /// Analytics window with responsive scroll viewer for comprehensive learning analytics display.
    /// Demonstrates modern C# features and WPF best practices with professional UI design.
    /// </summary>
    public partial class AnalyticsWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the AnalyticsWindow with analytics data.
        /// </summary>
        /// <param name="analyticsData">Comprehensive analytics data to display</param>
        public AnalyticsWindow(AnalyticsData analyticsData)
        {
            InitializeComponent();
            LoadAnalyticsData(analyticsData);
        }

        /// <summary>
        /// Loads and displays the analytics data in the responsive scroll viewer.
        /// Uses modern C# features for data presentation and UI generation.
        /// </summary>
        /// <param name="data">Analytics data to display</param>
        private void LoadAnalyticsData(AnalyticsData data)
        {
            try
            {
                // Populate Task Analytics
                PopulateTaskAnalytics(data);

                // Populate Weekly Performance
                PopulateWeeklyPerformance(data);

                // Populate Level Distribution
                PopulateLevelDistribution(data);

                // Populate Suggestion Analytics
                PopulateSuggestionAnalytics(data);

                // Populate Learning Momentum
                PopulateLearningMomentum(data);

                // Populate Modern Features
                PopulateModernFeatures();
            }
            catch (Exception ex)
            {
                // Error handling with user-friendly message
                var errorBlock = new TextBlock
                {
                    Text = $"Error loading analytics: {ex.Message}",
                    Foreground = new SolidColorBrush(Colors.Red),
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(10)
                };
                AnalyticsContent.Children.Add(errorBlock);
            }
        }

        /// <summary>
        /// Populates task analytics section with comprehensive statistics.
        /// </summary>
        private void PopulateTaskAnalytics(AnalyticsData data)
        {
            var items = new[]
            {
                $"• Total Tasks: {data.Total} ({data.CompletionPercentage:F1}% completion rate)",
                $"• Distribution: {data.Completed} completed, {data.Pending} pending",
                $"• Dominant Level: {data.MostCommonLevel}",
                $"• Average Completion Time: {data.AverageCompletionDays:F1} days"
            };

            foreach (var item in items)
            {
                TaskAnalyticsContent.Children.Add(CreateContentTextBlock(item));
            }
        }

        /// <summary>
        /// Populates weekly performance section with goal tracking.
        /// </summary>
        private void PopulateWeeklyPerformance(AnalyticsData data)
        {
            // Update header with emoji based on goal achievement
            var goalStatusEmoji = data.GoalAchieved switch
            {
                true when data.WeekProgress >= 100 => "🏆",
                true => "🎯",
                false when data.WeekProgress >= 80 => "📈",
                false when data.WeekProgress >= 50 => "⚡",
                _ => "🚀"
            };

            WeeklyHeaderText.Text = $"📅 WEEKLY PERFORMANCE {goalStatusEmoji}";

            var items = new[]
            {
                $"• Target: {data.WeeklyGoal} tasks/week",
                $"• Progress: {data.WeekCompleted}/{data.WeekTotal} ({data.WeekProgress:F1}%)",
                $"• Status: {(data.GoalAchieved ? "🎯 GOAL ACHIEVED!" : "📈 Making Great Progress!")}",
                $"• Streak Impact: {(data.GoalAchieved ? "Positive momentum maintained" : "Room for improvement")}"
            };

            foreach (var item in items)
            {
                WeeklyAnalyticsContent.Children.Add(CreateContentTextBlock(item));
            }
        }

        /// <summary>
        /// Populates level distribution section with LINQ-based analysis.
        /// </summary>
        private void PopulateLevelDistribution(AnalyticsData data)
        {
            foreach (var level in data.LevelAnalysis)
            {
                LevelDistributionContent.Children.Add(CreateContentTextBlock($"   • {level}"));
            }
        }

        /// <summary>
        /// Populates suggestion ecosystem analytics.
        /// </summary>
        private void PopulateSuggestionAnalytics(AnalyticsData data)
        {
            var items = new[]
            {
                $"• Library Size: {data.SuggestionAnalytics.Total} suggestions",
                $"• Active: {data.SuggestionAnalytics.Active} suggestions",
                $"• Categories: {data.SuggestionAnalytics.ByCategory}",
                $"• Most Popular: {data.SuggestionAnalytics.MostPopularCategory}",
                $"• Conversion Rate: {data.SuggestionAnalytics.ConversionRate:F1}%"
            };

            foreach (var item in items)
            {
                SuggestionAnalyticsContent.Children.Add(CreateContentTextBlock(item));
            }
        }

        /// <summary>
        /// Populates learning momentum section with streak information.
        /// </summary>
        private void PopulateLearningMomentum(AnalyticsData data)
        {
            var streakMessage = data.CurrentStreak switch
            {
                0 => "🌱 Start your journey!",
                1 => "🔥 Great start!",
                < 7 => $"⚡ {data.CurrentStreak}-day streak!",
                < 30 => $"🚀 Amazing {data.CurrentStreak}-day streak!",
                _ => $"🏆 LEGENDARY {data.CurrentStreak}-day streak!"
            };

            var items = new[]
            {
                streakMessage,
                $"• Current Streak: {data.CurrentStreak} days",
                $"• Best Streak: {data.BestStreak} days",
                $"• Weekly Consistency: {data.WeeklyConsistency:F1}%",
                $"• Learning Velocity: {data.LearningVelocity:F1} tasks/week"
            };

            foreach (var item in items)
            {
                LearningMomentumContent.Children.Add(CreateContentTextBlock(item));
            }
        }

        /// <summary>
        /// Populates modern C# features demonstration section.
        /// </summary>
        private void PopulateModernFeatures()
        {
            var features = new[]
            {
                "✅ Tuple return types & multi-value deconstruction",
                "✅ Async/await for responsive UI operations",
                "✅ Pattern matching with switch expressions & guards",
                "✅ LINQ method chaining & complex data queries",
                "✅ Raw string literals for clean multi-line formatting",
                "✅ Record types for immutable data structures",
                "✅ ObservableCollection with property notifications",
                "✅ Generic constraints in service architecture",
                "✅ Nullable reference types for null safety",
                "✅ Custom delegates & functional programming",
                "✅ Local functions for encapsulated logic",
                "✅ Advanced XAML data binding patterns",
                "✅ Expression-bodied members & property syntax",
                "✅ Custom exception handling with DataServiceException",
                "✅ Responsive scroll viewers with modern UI design"
            };

            foreach (var feature in features)
            {
                ModernFeaturesContent.Children.Add(CreateContentTextBlock(feature));
            }
        }

        /// <summary>
        /// Creates a styled TextBlock for content display.
        /// </summary>
        /// <param name="text">Text content</param>
        /// <returns>Styled TextBlock</returns>
        private TextBlock CreateContentTextBlock(string text)
        {
            return new TextBlock
            {
                Text = text,
                Style = (Style)FindResource("SectionContentStyle")
            };
        }

        /// <summary>
        /// Handles the close button click event.
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    /// <summary>
    /// Data model for analytics information with modern C# features.
    /// Demonstrates record types and comprehensive data encapsulation.
    /// </summary>
    public record AnalyticsData(
        int Total,
        int Completed,
        int Pending,
        double CompletionPercentage,
        string MostCommonLevel,
        int WeekCompleted,
        int WeekTotal,
        double WeekProgress,
        bool GoalAchieved,
        int WeeklyGoal,
        int CurrentStreak,
        int BestStreak,
        double WeeklyConsistency,
        double LearningVelocity,
        double AverageCompletionDays,
        List<string> LevelAnalysis,
        SuggestionAnalyticsData SuggestionAnalytics
    );

    /// <summary>
    /// Suggestion analytics data model using record type.
    /// </summary>
    public record SuggestionAnalyticsData(
        int Total,
        int Active,
        string ByCategory,
        string MostPopularCategory,
        double ConversionRate
    );
}
