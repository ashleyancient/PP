using LicenseVault.Models;
using LicenseVault.ViewModels;
using LicenseVault.Views.Dialogs;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace LicenseVault.Views.Pages;

public partial class SoftwarePage : Page
{
    private SoftwareListViewModel _vm;

    public SoftwarePage()
    {
        InitializeComponent();
        _vm = App.Services.GetRequiredService<SoftwareListViewModel>();
        DataContext = _vm;

        _vm.ShowToast += msg => ShowToast(msg);
        _vm.EditRequested += OpenEditDialog;
        _vm.PropertyChanged += (s, ev) =>
        {
            if (ev.PropertyName == nameof(_vm.IsDetailPanelOpen))
                AnimateDetailPanel(_vm.IsDetailPanelOpen);
        };
    }

    protected override async void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await _vm.LoadAsync();
    }

    private void AnimateDetailPanel(bool open)
    {
        var anim = new GridLengthAnimation
        {
            From = DetailCol.Width,
            To = open ? new GridLength(380) : new GridLength(0),
            Duration = TimeSpan.FromMilliseconds(250)
        };
        DetailCol.BeginAnimation(ColumnDefinition.WidthProperty, anim);
    }

    public void TriggerAddSoftware() => OpenEditDialog(null);

    private void AddButton_Click(object sender, RoutedEventArgs e)
        => OpenEditDialog(null);

    private async void OpenEditDialog(Software? software)
    {
        var dialogVm = new AddEditSoftwareViewModel(software);
        var dialog = new AddEditSoftwareDialog { DataContext = dialogVm };

        var result = await DialogHost.Show(dialog, "RootDialog");
        if (result?.ToString() == "True")
        {
            var sw = dialogVm.ToSoftware();
            await _vm.SaveSoftwareAsync(sw);
        }
    }

    private void DetailPanel_CloseRequested(object sender, RoutedEventArgs e)
        => _vm.SelectedSoftware = null;

    private void DetailPanel_EditRequested(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Software sw)
            OpenEditDialog(sw);
    }

    private async void DetailPanel_DeleteRequested(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Software sw)
        {
            var result = MessageBox.Show(
                $"Удалить «{sw.Name}» и все связанные установки?\nЭто действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
                await _vm.DeleteSoftwareAsync(sw);
        }
    }

    private void ShowToast(string msg)
    {
        if (Window.GetWindow(this) is MainWindow main)
            main.ShowToast(msg);
    }
}

// Helper: animates GridLength
public class GridLengthAnimation : AnimationTimeline
{
    public GridLength From { get; set; }
    public GridLength To { get; set; }

    public override Type TargetPropertyType => typeof(GridLength);

    protected override Freezable CreateInstanceCore() => new GridLengthAnimation();

    public override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
    {
        double progress = animationClock.CurrentProgress ?? 0;
        double ease = progress < 0.5 ? 2 * progress * progress : -1 + (4 - 2 * progress) * progress;
        double fromVal = From.Value;
        double toVal = To.Value;
        return new GridLength(fromVal + (toVal - fromVal) * ease);
    }
}
