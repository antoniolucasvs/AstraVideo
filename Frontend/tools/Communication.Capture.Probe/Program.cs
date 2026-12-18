using Communication.Capture.Windows;

try
{
    var supported = CaptureDiagnostics.Probe();
    Console.WriteLine(supported ? "Windows Graphics Capture: supported; Direct3D11 device: OK. No pixels captured." : "Windows Graphics Capture: unavailable.");
    return supported ? 0 : 2;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Capture probe failed: {exception.GetType().Name} (0x{exception.HResult:X8}).");
    return 1;
}
