namespace Blazemotion.Timeline;

/// <summary>
/// Default implementation of frame context.
/// </summary>
public sealed class FrameContext : IFrameContext
{
    private int _currentFrame;
    private VideoConfig _videoConfig = new(1920, 1080, 30, 0);

    /// <inheritdoc />
    public int CurrentFrame => _currentFrame;

    /// <inheritdoc />
    public VideoConfig VideoConfig => _videoConfig;

    /// <inheritdoc />
    public TimeSpan CurrentTime => TimeSpan.FromSeconds((double)_currentFrame / _videoConfig.Fps);

    /// <inheritdoc />
    public event EventHandler<FrameChangedEventArgs>? FrameChanged;

    /// <inheritdoc />
    public void SetFrame(int frame)
    {
        if (frame < 0)
            throw new ArgumentOutOfRangeException(nameof(frame), "Frame must be non-negative.");

        var previousFrame = _currentFrame;
        _currentFrame = frame;
        FrameChanged?.Invoke(this, new FrameChangedEventArgs(frame, previousFrame));
    }

    /// <inheritdoc />
    public void SetVideoConfig(VideoConfig config)
    {
        _videoConfig = config ?? throw new ArgumentNullException(nameof(config));
    }
}
