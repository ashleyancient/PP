using System.Windows.Controls;

namespace LicenseVault.Services;

public class NavigationService
{
    private Frame? _frame;

    public void SetFrame(Frame frame) => _frame = frame;

    public void NavigateTo(Page page)
    {
        _frame?.Navigate(page);
    }

    public void GoBack()
    {
        if (_frame?.CanGoBack == true)
            _frame.GoBack();
    }
}
