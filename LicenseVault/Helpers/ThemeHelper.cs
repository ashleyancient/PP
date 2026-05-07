using MaterialDesignThemes.Wpf;
using MaterialDesignColors;
using System.Windows;

namespace LicenseVault;

public static class ThemeHelper
{
    public static void ApplyTheme(bool isDark)
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();
        theme.SetBaseTheme(isDark ? BaseTheme.Dark : BaseTheme.Light);
        paletteHelper.SetTheme(theme);
    }

    public static void ApplyInitialTheme()
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();
        theme.SetBaseTheme(BaseTheme.Dark);
        theme.SetPrimaryColor(System.Windows.Media.Color.FromRgb(103, 80, 164));
        theme.SetSecondaryColor(System.Windows.Media.Color.FromRgb(0, 188, 212));
        paletteHelper.SetTheme(theme);
    }
}
