namespace Communication.Capture;

public sealed class UnsupportedScreenCaptureService : IScreenCaptureService
{
    public bool IsSupported => false;
    public bool IsCapturing => false;
    public CaptureSource? Source => null;
    public Task<bool> SelectAndStartAsync(nint ownerWindowHandle) => throw new PlatformNotSupportedException("A captura de tela ainda não está disponível neste sistema.");
    public IAsyncEnumerable<CapturedFrame> ReadFramesAsync(CancellationToken cancellationToken = default) => throw new PlatformNotSupportedException();
    public Task StopAsync() => Task.CompletedTask;
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
