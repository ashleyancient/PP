using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LicenseVault.Converters;

// Converts usage % to color: green → orange → red
public class SeatsToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double pct = value is double d ? d : (value is int i ? i : 0);

        if (pct >= 90) return new SolidColorBrush(Color.FromRgb(244, 67, 54));
        if (pct >= 70) return new SolidColorBrush(Color.FromRgb(255, 152, 0));
        return new SolidColorBrush(Color.FromRgb(76, 175, 80));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

// Returns (used / total) as double for ProgressBar.Value when Maximum=total
public class SeatsUsageValueConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length >= 2 && values[0] is int used && values[1] is int total)
            return (double)used;
        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
