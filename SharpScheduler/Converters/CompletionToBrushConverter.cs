using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SharpScheduler.Converters
{    /// <summary>
     /// Converts boolean completion status to appropriate background brush colors for visual feedback.
     /// Focus: Demonstrate WPF value converter pattern, IValueConverter interface implementation,
     /// custom data binding transformations, and UI visual feedback design patterns.
     /// </summary>
    public class CompletionToBrushConverter : IValueConverter
    {
        /// <summary>
        /// Converts a boolean completion value to a SolidColorBrush for visual representation.
        /// Demonstrates pattern matching, RGB color creation, and conditional expressions.
        /// </summary>
        /// <param name="value">Boolean indicating task completion status</param>
        /// <param name="targetType">Target type for the conversion (typically Brush)</param>
        /// <param name="parameter">Optional converter parameter (not used)</param>
        /// <param name="culture">Culture information for localization (not used)</param>
        /// <returns>Light green brush for completed tasks, white brush for pending tasks</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
            {
                return isCompleted
                    ? new SolidColorBrush(Color.FromRgb(220, 255, 220))  // Light green for completed
                    : new SolidColorBrush(Color.FromRgb(255, 255, 255));  // White for pending
            }

            return new SolidColorBrush(Colors.White);
        }

        /// <summary>
        /// Reverse conversion is not supported for this converter.
        /// Throws NotImplementedException as brush-to-boolean conversion is not meaningful.
        /// </summary>
        /// <param name="value">Brush value to convert back</param>
        /// <param name="targetType">Target type for reverse conversion</param>
        /// <param name="parameter">Optional converter parameter</param>
        /// <param name="culture">Culture information for localization</param>
        /// <returns>Not supported - throws NotImplementedException</returns>
        /// <exception cref="NotImplementedException">Always thrown as reverse conversion is not supported</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}