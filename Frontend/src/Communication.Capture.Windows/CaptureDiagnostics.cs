namespace Communication.Capture.Windows;

public static class CaptureDiagnostics
{
    /// <summary>Checks OS support and creates/releases the GPU device without capturing pixels or opening a picker.</summary>
    public static bool Probe()
    {
        if (!global::Windows.Graphics.Capture.GraphicsCaptureSession.IsSupported()) return false;
        using var device = Direct3DDeviceFactory.Create();
        return true;
    }
}
