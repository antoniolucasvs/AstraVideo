namespace Communication.Capture;

public static class FrameScaler
{
    public static CapturedFrame Fit720p(CapturedFrame frame)
    {
        var scale = Math.Min(1d, Math.Min(1280d / frame.Width, 720d / frame.Height));
        if (scale >= 1) return frame;
        var width = Math.Max(1, (int)(frame.Width * scale));
        var height = Math.Max(1, (int)(frame.Height * scale));
        var pixels = new byte[checked(width * height * 4)];
        for (var y = 0; y < height; y++)
        {
            var sourceY = y * frame.Height / height;
            for (var x = 0; x < width; x++)
            {
                var sourceIndex = (sourceY * frame.Width + x * frame.Width / width) * 4;
                frame.Pixels.AsSpan(sourceIndex, 4).CopyTo(pixels.AsSpan((y * width + x) * 4, 4));
            }
        }
        return new(width, height, pixels, frame.Timestamp);
    }
}
