using MaterialDesignThemes.Wpf;
using System.Windows;
using System.Windows.Controls;

namespace LicenseVault.Views.Dialogs;

public partial class ChangePasswordDialog : UserControl
{
    public ChangePasswordDialog()
    {
        InitializeComponent();
    }

    private void SaveBtn_Click(object sender, RoutedEventArgs e)
    {
        if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
        {
            MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (NewPasswordBox.Password.Length < 4)
        {
            MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogHost.CloseDialogCommand.Execute(NewPasswordBox.Password, this);
    }
}
