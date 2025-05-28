using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SharpScheduler.Converters
{
    public class CompletionToBrushConverter : IValueConverter
    {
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

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}