using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace SharpScheduler.Converters
{
    /// <summary>
    /// Converts between List&lt;string&gt; and comma-separated string for two-way binding.
    /// Supports both Prerequisites and Keywords fields with proper validation and formatting.
    /// Demonstrates bidirectional data conversion patterns in WPF applications.
    /// </summary>
    public class StringListConverter : IValueConverter
    {
        /// <summary>
        /// Converts a List&lt;string&gt; to a comma-separated display string.
        /// Uses LINQ and string operations for clean, formatted output.
        /// Returns empty string if the list is empty or null.
        /// </summary>
        /// <param name="value">List&lt;string&gt; containing items to display</param>
        /// <param name="targetType">Target type for the conversion (typically string)</param>
        /// <param name="parameter">Optional converter parameter (not used)</param>
        /// <param name="culture">Culture information for localization (not used)</param>
        /// <returns>Comma-separated string of items, or empty string if null/empty</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<string> items)
            {
                return string.Join(", ", items.Where(item => !string.IsNullOrWhiteSpace(item)));
            }
            return string.Empty;
        }

        /// <summary>
        /// Converts a comma-separated string back to a List&lt;string&gt;.
        /// Handles trimming whitespace, removing empty entries, and null input.
        /// Demonstrates string parsing and collection creation patterns.
        /// </summary>
        /// <param name="value">Comma-separated string to convert</param>
        /// <param name="targetType">Target type (List&lt;string&gt;)</param>
        /// <param name="parameter">Optional converter parameter (not used)</param>
        /// <param name="culture">Culture information for localization (not used)</param>
        /// <returns>List&lt;string&gt; containing parsed items</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text && !string.IsNullOrWhiteSpace(text))
            {
                return text.Split(',')
                          .Select(item => item.Trim())
                          .Where(item => !string.IsNullOrWhiteSpace(item))
                          .ToList();
            }
            return new List<string>();
        }
    }
}
