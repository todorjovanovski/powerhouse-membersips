using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PowerhouseMemberships.Converters;

public class StatusToBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string status)
        {
            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                return Brushes.LightGreen;

            if (status.Equals("Expired", StringComparison.OrdinalIgnoreCase))
                return Brushes.LightCoral;
        }

        return Brushes.Transparent; // default
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}