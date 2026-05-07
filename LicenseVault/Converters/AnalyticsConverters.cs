using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LicenseVault.Converters;

public class DaysLeftToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int days)
            return days < 0 ? "Просрочено" : $"{days} дн.";
        return "—";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ExpiryBadgeBgConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool expired = value is bool b && b;
        return new SolidColorBrush(expired
            ? Color.FromArgb(64, 239, 83, 80)
            : Color.FromArgb(64, 255, 152, 0));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ExpiryBadgeFgConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool expired = value is bool b && b;
        return new SolidColorBrush(expired
            ? Color.FromRgb(239, 83, 80)
            : Color.FromRgb(255, 167, 38));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
