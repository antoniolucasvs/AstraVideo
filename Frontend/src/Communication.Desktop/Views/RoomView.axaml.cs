using Avalonia.Input.Platform;
using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Communication.Desktop.ViewModels;

namespace Communication.Desktop.Views;

public partial class RoomView : UserControl
{
    public RoomView() => InitializeComponent();

    private async void CopyCode(object? sender, RoutedEventArgs args)
    {
        if (DataContext is not RoomViewModel room) return;
        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard is null) { room.Message = "Não foi possível acessar a área de transferência."; return; }
            await clipboard.SetTextAsync(room.Code);
            room.Message = "Código da prévia copiado!";
        }
        catch (Exception)
        {
            room.Message = "Não foi possível copiar o código. Tente novamente.";
        }
    }
}

