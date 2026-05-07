using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LicenseVault.Converters;

public class DateToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DateTime? date || !date.HasValue)
            return new SolidColorBrush(Color.FromRgb(76, 175, 80));

        var days = (date.Value.Date - DateTime.Today).TotalDays;

        if (days < 0) return new SolidColorBrush(Color.FromRgb(244, 67, 54));
        if (days <= 30) return new SolidColorBrush(Color.FromRgb(255, 152, 0));
        return new SolidColorBrush(Color.FromRgb(76, 175, 80));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
