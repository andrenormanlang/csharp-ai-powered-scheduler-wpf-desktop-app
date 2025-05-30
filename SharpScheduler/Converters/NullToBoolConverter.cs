using System;
using System.Globalization;
using System.Windows.Data;

namespace SharpScheduler.Converters
{
    /// <summary>
    /// Converts null values to boolean for enabling/disabling UI controls based on data presence.
    /// Demonstrates simple null checking patterns and WPF data binding scenarios.
    /// Commonly used for button enabling/disabling based on selected items or data availability.
    /// </summary>
    public class NullToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Converts any object to boolean based on null check.
        /// Returns true if value is not null, false if value is null.
        /// Useful for binding UI element visibility or enabled state to data presence.
        /// </summary>
        /// <param name="value">Object to check for null</param>
        /// <param name="targetType">Target type for the conversion (typically bool)</param>
        /// <param name="parameter">Optional converter parameter (not used)</param>
        /// <param name="culture">Culture information for localization (not used)</param>
        /// <returns>True if value is not null, false otherwise</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }

        /// <summary>
        /// Reverse conversion is not supported for this converter.
        /// Throws NotImplementedException as boolean-to-object conversion is not meaningful.
        /// </summary>
        /// <param name="value">Boolean value to convert back</param>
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