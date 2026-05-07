using System.Windows;
using System.Windows.Controls;

namespace LicenseVault.Controls;

public partial class SoftwareDetailPanel : UserControl
{
    public static readonly RoutedEvent CloseRequestedEvent =
        EventManager.RegisterRoutedEvent(nameof(CloseRequested), RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(SoftwareDetailPanel));

    public static readonly RoutedEvent EditRequestedEvent =
        EventManager.RegisterRoutedEvent(nameof(EditRequested), RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(SoftwareDetailPanel));

    public static readonly RoutedEvent DeleteRequestedEvent =
        EventManager.RegisterRoutedEvent(nameof(DeleteRequested), RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(SoftwareDetailPanel));

    public event RoutedEventHandler CloseRequested
    {
        add => AddHandler(CloseRequestedEvent, value);
        remove => RemoveHandler(CloseRequestedEvent, value);
    }

    public event RoutedEventHandler EditRequested
    {
        add => AddHandler(EditRequestedEvent, value);
        remove => RemoveHandler(EditRequestedEvent, value);
    }

    public event RoutedEventHandler DeleteRequested
    {
        add => AddHandler(DeleteRequestedEvent, value);
        remove => RemoveHandler(DeleteRequestedEvent, value);
    }

    public SoftwareDetailPanel()
    {
        InitializeComponent();
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
        => RaiseEvent(new RoutedEventArgs(CloseRequestedEvent, this));

    private void EditBtn_Click(object sender, RoutedEventArgs e)
        => RaiseEvent(new RoutedEventArgs(EditRequestedEvent, this));

    private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        => RaiseEvent(new RoutedEventArgs(DeleteRequestedEvent, this));
}
