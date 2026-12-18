using Avalonia.Controls;
using Communication.Desktop.ViewModels;

namespace Communication.Desktop.Views;

public partial class MainWindow : Window
{
    private bool readyToClose;
    public MainWindow()
    {
        InitializeComponent();
        Closing += async (_, args) =>
        {
            if (readyToClose) return;
            if (DataContext is not MainViewModel main || main.Navigation.CurrentViewModel is not RoomViewModel room) return;
            args.Cancel = true;
            await room.Screen.DisposeAsync();
            readyToClose = true;
            Close();
        };
    }
}
