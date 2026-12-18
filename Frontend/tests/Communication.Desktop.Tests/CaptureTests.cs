using Communication.Capture;
using Communication.Desktop.Services.Capture;

namespace Communication.Desktop.Tests;

public sealed class CaptureTests
{
    [Theory]
    [InlineData(1920, 1080, 1280, 720)]
    [InlineData(1080, 1920, 405, 720)]
    [InlineData(2560, 1080, 1280, 540)]
    [InlineData(640, 480, 640, 480)]
    public void Frames_fit_720p_without_upscaling(int width, int height, int expectedWidth, int expectedHeight)
    {
        var source = new CapturedFrame(width, height, new byte[width * height * 4], TimeSpan.FromSeconds(1));
        var frame = FrameScaler.Fit720p(source);
        Assert.Equal(expectedWidth, frame.Width);
        Assert.Equal(expectedHeight, frame.Height);
        Assert.Equal(expectedWidth * expectedHeight * 4, frame.Pixels.Length);
        Assert.Equal(source.Timestamp, frame.Timestamp);
    }

    [Fact]
    public async Task Cancelled_picker_does_not_start_preview()
    {
        var fake = new FakeCapture();
        var preview = new ScreenPreview(fake);
        await preview.ToggleAsync(1);
        Assert.False(preview.IsSharing);
        Assert.False(preview.IsBusy);
        Assert.Null(preview.Image);
        await preview.DisposeAsync();
        Assert.True(fake.Disposed);
    }

    [Fact]
    public async Task Unsupported_capture_reports_message_without_opening_picker()
    {
        var preview = new ScreenPreview(new UnsupportedScreenCaptureService());
        await preview.ToggleAsync(1);
        Assert.False(preview.IsSharing);
        Assert.Contains("não está disponível", preview.Status);
        await preview.DisposeAsync();
    }

    private sealed class FakeCapture : IScreenCaptureService
    {
        public bool IsSupported => true;
        public bool IsCapturing => false;
        public CaptureSource? Source => null;
        public bool Disposed { get; private set; }
        public Task<bool> SelectAndStartAsync(nint ownerWindowHandle) => Task.FromResult(false);
        public IAsyncEnumerable<CapturedFrame> ReadFramesAsync(CancellationToken cancellationToken = default) => throw new InvalidOperationException("Cancelled selection must not read pixels.");
        public Task StopAsync() => Task.CompletedTask;
        public ValueTask DisposeAsync() { Disposed = true; return ValueTask.CompletedTask; }
    }
}
