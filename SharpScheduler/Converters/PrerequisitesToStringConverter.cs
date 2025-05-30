using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace SharpScheduler.Converters
{
    /// <summary>
    /// Converts a list of prerequisite strings to a formatted display string for UI presentation.
    /// Demonstrates LINQ usage, string manipulation, and collection processing in data converters.
    /// Used for displaying prerequisite information in a user-friendly comma-separated format.
    /// </summary>
    public class PrerequisitesToStringConverter : IValueConverter
    {
        /// <summary>
        /// Converts a List&lt;string&gt; of prerequisites to a comma-separated display string.
        /// Uses LINQ Any() for collection checking and string.Join() for concatenation.
        /// Returns "None" if the list is empty or null, providing consistent user feedback.
        /// </summary>
        /// <param name="value">List&lt;string&gt; containing prerequisite items</param>
        /// <param name="targetType">Target type for the conversion (typically string)</param>
        /// <param name="parameter">Optional converter parameter (not used)</param>
        /// <param name="culture">Culture information for localization (not used)</param>
        /// <returns>Comma-separated string of prerequisites, or "None" if empty</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<string> prerequisites)
            {
                return prerequisites.Any() ? string.Join(", ", prerequisites) : "None";
            }
            return "None";
        }

        /// <summary>
        /// Reverse conversion is not supported for this converter.
        /// Throws NotImplementedException as string-to-list conversion requires complex parsing logic.
        /// </summary>
        /// <param name="value">String value to convert back</param>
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
