namespace Blazemotion.Timeline;

/// <summary>
/// Configuration for a video composition.
/// </summary>
public sealed record VideoConfig
{
    /// <summary>
    /// The width of the video composition in pixels.
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// The height of the video composition in pixels.
    /// </summary>
    public int Height { get; init; }

    /// <summary>
    /// The frames per second of the video composition.
    /// </summary>
    public int Fps { get; init; }

    /// <summary>
    /// The total duration of the video composition in frames.
    /// </summary>
    public int DurationInFrames { get; init; }

    /// <summary>
    /// The duration of the video composition as a TimeSpan.
    /// </summary>
    public TimeSpan Duration => TimeSpan.FromSeconds((double)DurationInFrames / Fps);

    /// <summary>
    /// Creates a new video configuration.
    /// </summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="fps">The frames per second.</param>
    /// <param name="durationInFrames">The duration in frames.</param>
    public VideoConfig(int width, int height, int fps, int durationInFrames)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width), "Width must be greater than zero.");
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
        if (fps <= 0) throw new ArgumentOutOfRangeException(nameof(fps), "FPS must be greater than zero.");
        if (durationInFrames < 0) throw new ArgumentOutOfRangeException(nameof(durationInFrames), "Duration in frames must be non-negative.");

        Width = width;
        Height = height;
        Fps = fps;
        DurationInFrames = durationInFrames;
    }
}
