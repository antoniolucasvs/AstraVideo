using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Communication.Capture;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Communication.Desktop.Services.Capture;

public sealed partial class ScreenPreview : ObservableObject
{
    public event EventHandler? FrameUpdated;
    private readonly IScreenCaptureService capture;
    private readonly SemaphoreSlim lifecycle = new(1, 1);
    private CancellationTokenSource? cancellation;
    private Task? reader;
    private bool disposed;
    [ObservableProperty] private WriteableBitmap? image;
    [ObservableProperty] private bool isSharing;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string status = "";
    [ObservableProperty] private string sourceName = "";

    public ScreenPreview(IScreenCaptureService? capture = null)
    {
        this.capture = capture ?? CreateCapture();
    }

    private static IScreenCaptureService CreateCapture()
    {
#if WINDOWS
        return new Communication.Capture.Windows.WindowsScreenCaptureService();
#else
        return new UnsupportedScreenCaptureService();
#endif
    }

    public async Task ToggleAsync(nint owner)
    {
        if (!await lifecycle.WaitAsync(0)) return;
        IsBusy = true;
        try
        {
            if (disposed) return;
            if (IsSharing) { await StopCoreAsync(); return; }
            if (!capture.IsSupported) { Status = "A captura de tela ainda não está disponível neste sistema."; return; }
            if (cancellation is not null) await StopCoreAsync();
            Status = "";
            if (!await capture.SelectAndStartAsync(owner)) return;
            SourceName = capture.Source?.Name ?? "Tela";
            IsSharing = true;
            cancellation = new CancellationTokenSource();
            reader = ReadAsync(cancellation.Token);
        }
        catch (Exception) { await StopCoreAsync(); Status = "Não foi possível iniciar a captura. Tente selecionar outra tela ou janela."; }
        finally { IsBusy = false; lifecycle.Release(); }
    }

    private async Task ReadAsync(CancellationToken token)
    {
        try
        {
            await foreach (var frame in capture.ReadFramesAsync(token).ConfigureAwait(false))
            {
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    if (token.IsCancellationRequested) return;
                    if (Image is null || Image.PixelSize.Width != frame.Width || Image.PixelSize.Height != frame.Height)
                    {
                        var previous = Image;
                        Image = new WriteableBitmap(new PixelSize(frame.Width, frame.Height), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Opaque);
                        previous?.Dispose();
                    }
                    using var buffer = Image.Lock();
                    for (var row = 0; row < frame.Height; row++)
                        Marshal.Copy(frame.Pixels, row * frame.Stride, buffer.Address + row * buffer.RowBytes, frame.Stride);
                    FrameUpdated?.Invoke(this, EventArgs.Empty);
                });
            }
            await Dispatcher.UIThread.InvokeAsync(() => Status = "A fonte de captura foi encerrada.");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception) { await Dispatcher.UIThread.InvokeAsync(() => Status = "A captura foi interrompida. Tente novamente."); }
        finally
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {

                IsSharing = false;
                var previous = Image; Image = null; previous?.Dispose();
            });
        }
    }

    public async Task StopAsync()
    {
        await lifecycle.WaitAsync();
        try { await StopCoreAsync(); }
        finally { lifecycle.Release(); }
    }

    private async Task StopCoreAsync()
    {
        cancellation?.Cancel();
        try { await capture.StopAsync(); }
        catch (Exception) { Status = "Não foi possível finalizar a captura normalmente."; }
        finally
        {
            if (reader is not null) await reader;
            reader = null;
            cancellation?.Dispose(); cancellation = null;
            IsSharing = false;
            var previous = Image; Image = null; previous?.Dispose();
            SourceName = "";
        }
    }

    public async Task DisposeAsync()
    {
        await lifecycle.WaitAsync();
        try
        {
            if (disposed) return;
            disposed = true;
            await StopCoreAsync();
            await capture.DisposeAsync();
        }
        catch (Exception) { Status = "A captura foi encerrada."; }
        finally { lifecycle.Release(); }
    }
}



