using LicenseVault.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace LicenseVault.Views.Dialogs;

public partial class AddEditSoftwareDialog : UserControl
{
    public AddEditSoftwareDialog()
    {
        InitializeComponent();
    }

    private void LicKeyBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is AddEditSoftwareViewModel vm)
            vm.LicenseKey = LicKeyBox.Password;
    }
}
