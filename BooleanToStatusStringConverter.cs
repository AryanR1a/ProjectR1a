using System;
using System.Globalization;
using System.Windows.Data;

namespace ProjectR1a
{
    public class BooleanToStatusStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
            {
                return isCompleted ? "Status: Completed" : "Status: In Progress";
            }
            return "Status: Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
