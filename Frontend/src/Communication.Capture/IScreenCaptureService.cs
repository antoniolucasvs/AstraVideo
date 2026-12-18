namespace Communication.Capture;

/// <summary>Owned BGRA8 pixels, tightly packed. The consumer may retain the array.</summary>
public sealed record CapturedFrame(int Width, int Height, byte[] Pixels, TimeSpan Timestamp)
{
    public int Stride => checked(Width * 4);
}

public sealed record CaptureSource(string Name, int Width, int Height);

/// <summary>One consumer per session. Selection must run on the owning window's UI thread.</summary>
public interface IScreenCaptureService : IAsyncDisposable
{
    bool IsSupported { get; }
    bool IsCapturing { get; }
    CaptureSource? Source { get; }
    /// <summary>Shows the system picker. False means the user cancelled; no capture starts.</summary>
    Task<bool> SelectAndStartAsync(nint ownerWindowHandle);
    IAsyncEnumerable<CapturedFrame> ReadFramesAsync(CancellationToken cancellationToken = default);
    Task StopAsync();
}
