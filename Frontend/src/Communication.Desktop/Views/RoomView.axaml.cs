using Communication.Desktop.Services.Capture;
using Avalonia.Input.Platform;
using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Communication.Desktop.ViewModels;

namespace Communication.Desktop.Views;

public partial class RoomView : UserControl
{
    private ScreenPreview? observed;
    public RoomView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (observed is not null) observed.FrameUpdated -= RefreshPreview;
            observed = (DataContext as RoomViewModel)?.Screen;
            if (observed is not null) observed.FrameUpdated += RefreshPreview;
        };
        DetachedFromVisualTree += async (_, _) =>
        {
            if (observed is not null)
            {
                observed.FrameUpdated -= RefreshPreview;
                await observed.DisposeAsync();
            }
        };
    }

    private void RefreshPreview(object? sender, EventArgs args) => CaptureImage.InvalidateVisual();

    private async void ToggleScreen(object? sender, RoutedEventArgs args)
    {
        if (DataContext is RoomViewModel room)
        {
            var handle = TopLevel.GetTopLevel(this)?.TryGetPlatformHandle()?.Handle ?? 0;
            await room.PreviewScreenCommand.ExecuteAsync(handle);
        }
    }

    private async void CopyCode(object? sender, RoutedEventArgs args)
    {
        if (DataContext is not RoomViewModel room) return;
        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard is null) { room.Message = "Não foi possível acessar a área de transferência."; return; }
            await clipboard.SetTextAsync(room.Code);
            room.Message = "Código copiado!";
        }
        catch (Exception)
        {
            room.Message = "Não foi possível copiar o código. Tente novamente.";
        }
    }
}



