using Avalonia;
using Avalonia.Controls;

namespace Communication.Desktop.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
        SizeChanged += (_, _) => UpdateLayoutForWidth();
    }

    private void UpdateLayoutForWidth()
    {
        var narrow = Bounds.Width < 760;
        Dashboard.ColumnDefinitions = new ColumnDefinitions(narrow ? "*" : "*,*");
        Dashboard.RowDefinitions = new RowDefinitions(narrow ? "Auto,Auto" : "Auto");
        Grid.SetColumn(FriendsPanel, narrow ? 0 : 1);
        Grid.SetRow(FriendsPanel, narrow ? 1 : 0);
        CallsPanel.Padding = narrow ? new Thickness(0, 16, 0, 32) : new Thickness(16, 24, 40, 24);
        FriendsPanel.Padding = narrow ? new Thickness(0, 32, 0, 16) : new Thickness(40, 24, 16, 24);
        FriendsPanel.BorderThickness = narrow ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
    }
}
