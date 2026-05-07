using LicenseVault.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LicenseVault.Converters;

public class ExpiryStatusTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DateTime? date || !date.HasValue)
            return "Бессрочно";

        var days = (date.Value.Date - DateTime.Today).TotalDays;
        if (days < 0) return $"Просрочена ({Math.Abs((int)days)} дн. назад)";
        if (days == 0) return "Истекает сегодня!";
        if (days <= 30) return $"Истекает через {(int)days} дн.";
        return $"Активна до {date.Value:dd.MM.yyyy}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AlertTypeToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is AlertType at)
        {
            return at switch
            {
                AlertType.Expired  => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                AlertType.Expiring => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                AlertType.OverLimit => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
            };
        }
        return new SolidColorBrush(Color.FromRgb(158, 158, 158));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AlertTypeToIconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is AlertType at)
        {
            return at switch
            {
                AlertType.Expired   => "AlertCircle",
                AlertType.Expiring  => "AlertOctagon",
                AlertType.OverLimit => "AccountMultiple",
                _ => "Bell"
            };
        }
        return "Bell";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AlertTypeToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is AlertType at)
        {
            return at switch
            {
                AlertType.Expired   => "ПРОСРОЧЕНО",
                AlertType.Expiring  => "ИСТЕКАЕТ",
                AlertType.OverLimit => "ПРЕВЫШЕНИЕ",
                _ => "ИНФО"
            };
        }
        return "ИНФО";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class CategoryToTextConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Map = new()
    {
        { "OS",       "ОС" },
        { "Office",   "Офис" },
        { "Antivirus","Антивирус" },
        { "Dev",      "Разработка" },
        { "Graphics", "Графика" },
        { "Other",    "Прочее" }
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value != null && Map.TryGetValue(value.ToString()!, out var t) ? t : value?.ToString() ?? "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class LicenseTypeToTextConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Map = new()
    {
        { "Single",       "Единичная" },
        { "Volume",       "Корпоративная" },
        { "Subscription", "Подписка" },
        { "OEM",          "OEM" },
        { "Freeware",     "Бесплатная" }
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value != null && Map.TryGetValue(value.ToString()!, out var t) ? t : value?.ToString() ?? "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class RoleToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value?.ToString() == "Admin" ? "Администратор" : "Просмотр";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class NullToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool isNull = value == null;
        bool show = Invert ? isNull : !isNull;
        return show ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ZeroToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int i) return i > 0 ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        return System.Windows.Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class DateTimeToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DateTime dt) return dt.ToString("dd.MM.yyyy");
        if (value is DateTime? dt2 && dt2.HasValue) return dt2.Value.ToString("dd.MM.yyyy");
        return "—";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && DateTime.TryParse(s, out var dt)) return dt;
        return null!;
    }
}

public class DecimalToCurrencyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is decimal d) return d == 0 ? "Бесплатно" : $"{d:N0} ₽";
        return "—";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
