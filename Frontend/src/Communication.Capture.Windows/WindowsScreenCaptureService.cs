using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace Communication.Capture.Windows;

/// <summary>Windows Graphics Capture proof of concept. No dependency on Avalonia or the backend.</summary>
public sealed class WindowsScreenCaptureService : IScreenCaptureService
{
    private readonly SemaphoreSlim lifecycle = new(1, 1);
    private readonly SemaphoreSlim processing = new(1, 1);
    private Direct3D11CaptureFramePool? pool;
    private GraphicsCaptureSession? session;
    private GraphicsCaptureItem? item;
    private IDirect3DDevice? device;
    private Channel<CapturedFrame>? frames;
    private bool disposed;
    private long lastFrameTicks;
    private volatile bool capturing;
    public bool IsSupported => GraphicsCaptureSession.IsSupported();
    public bool IsCapturing => capturing;
    public CaptureSource? Source { get; private set; }

    public async Task<bool> SelectAndStartAsync(nint ownerWindowHandle)
    {
        if (ownerWindowHandle == 0) throw new ArgumentException("A valid HWND is required.", nameof(ownerWindowHandle));
        await lifecycle.WaitAsync();
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (!IsSupported) throw new PlatformNotSupportedException("Windows Graphics Capture is unavailable.");
            if (capturing) throw new InvalidOperationException("Stop the current capture before selecting another source.");
            await ReleaseAsync();
            var picker = new GraphicsCapturePicker();
            WinRT.Interop.InitializeWithWindow.Initialize(picker, ownerWindowHandle);
            item = await picker.PickSingleItemAsync();
            if (item is null) return false;
            device = Direct3DDeviceFactory.Create();
            frames = Channel.CreateBounded<CapturedFrame>(new BoundedChannelOptions(1)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = true
            });
            Source = new(item.DisplayName, item.Size.Width, item.Size.Height);
            pool = Direct3D11CaptureFramePool.CreateFreeThreaded(device, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, item.Size);
            session = pool.CreateCaptureSession(item);
            pool.FrameArrived += FrameArrived;
            item.Closed += SourceClosed;
            lastFrameTicks = 0;
            capturing = true;
            session.StartCapture();
            return true;
        }
        catch
        {
            await ReleaseAsync();
            throw;
        }
        finally { lifecycle.Release(); }
    }

    public async IAsyncEnumerable<CapturedFrame> ReadFramesAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var channel = frames ?? throw new InvalidOperationException("Start capture before reading frames.");
        await foreach (var frame in channel.Reader.ReadAllAsync(cancellationToken)) yield return frame;
    }

    private async void FrameArrived(Direct3D11CaptureFramePool sender, object args)
    {
        if (!processing.Wait(0)) return;
        Exception? failure = null;
        try
        {
            if (!capturing || !ReferenceEquals(sender, pool)) return;
            var size = default(global::Windows.Graphics.SizeInt32);
            using (var frame = sender.TryGetNextFrame())
            {
                if (frame is null || frame.ContentSize.Width <= 0 || frame.ContentSize.Height <= 0) return;
                size = frame.ContentSize;
                var now = Stopwatch.GetTimestamp();
                if (lastFrameTicks != 0 && Stopwatch.GetElapsedTime(lastFrameTicks, now).TotalSeconds < 1d / 30) return;
                lastFrameTicks = now;
                using var bitmap = await SoftwareBitmap.CreateCopyFromSurfaceAsync(frame.Surface, BitmapAlphaMode.Ignore);
                var pixels = new byte[checked(bitmap.PixelWidth * bitmap.PixelHeight * 4)];
                var buffer = new global::Windows.Storage.Streams.Buffer((uint)pixels.Length);
                bitmap.CopyToBuffer(buffer);
                using var reader = DataReader.FromBuffer(buffer);
                reader.ReadBytes(pixels);
                if (capturing) frames?.Writer.TryWrite(FrameScaler.Fit720p(new(bitmap.PixelWidth, bitmap.PixelHeight, pixels, frame.SystemRelativeTime)));
            }
            if (capturing && device is not null && (Source?.Width != size.Width || Source?.Height != size.Height))
            {
                sender.Recreate(device, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, size);
                Source = new(item!.DisplayName, size.Width, size.Height);
            }
        }
        catch (Exception exception) { failure = exception; frames?.Writer.TryComplete(exception); }
        finally { processing.Release(); }
        if (failure is not null)
        {
            try { await StopAsync(); }
            catch (Exception exception) { frames?.Writer.TryComplete(exception); }
        }
    }

    private async void SourceClosed(GraphicsCaptureItem sender, object args)
    {
        if (!ReferenceEquals(sender, item)) return;
        try { await StopAsync(); }
        catch (Exception exception) { frames?.Writer.TryComplete(exception); }
    }

    public async Task StopAsync()
    {
        await lifecycle.WaitAsync();
        try { await ReleaseAsync(); }
        finally { lifecycle.Release(); }
    }

    private async Task ReleaseAsync()
    {
        capturing = false;
        if (pool is not null) pool.FrameArrived -= FrameArrived;
        if (item is not null) item.Closed -= SourceClosed;
        await processing.WaitAsync();
        try
        {
            var oldSession = session;
            var oldPool = pool;
            var oldDevice = device;
            session = null;
            pool = null;
            device = null;
            item = null;
            Source = null;
            frames?.Writer.TryComplete();
            frames = null;
            try { oldSession?.Dispose(); }
            finally
            {
                try { oldPool?.Dispose(); }
                finally { oldDevice?.Dispose(); }
            }
        }
        finally { processing.Release(); }
    }

    public async ValueTask DisposeAsync()
    {
        await lifecycle.WaitAsync();
        try { disposed = true; await ReleaseAsync(); }
        finally { lifecycle.Release(); }
    }
}



