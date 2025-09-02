namespace Blazemotion.Timeline;

/// <summary>
/// Provides context about the current frame being rendered.
/// </summary>
public interface IFrameContext
{
    /// <summary>
    /// The current frame number being rendered (0-based).
    /// </summary>
    int CurrentFrame { get; }

    /// <summary>
    /// The video configuration for the current composition.
    /// </summary>
    VideoConfig VideoConfig { get; }

    /// <summary>
    /// The current time of the composition.
    /// </summary>
    TimeSpan CurrentTime { get; }

    /// <summary>
    /// Event that is raised when the frame changes.
    /// </summary>
    event EventHandler<FrameChangedEventArgs>? FrameChanged;

    /// <summary>
    /// Sets the current frame.
    /// </summary>
    /// <param name="frame">The frame number to set.</param>
    void SetFrame(int frame);

    /// <summary>
    /// Sets the video configuration.
    /// </summary>
    /// <param name="config">The video configuration to set.</param>
    void SetVideoConfig(VideoConfig config);
}

/// <summary>
/// Event arguments for frame change events.
/// </summary>
public sealed class FrameChangedEventArgs : EventArgs
{
    /// <summary>
    /// The new frame number.
    /// </summary>
    public int Frame { get; }

    /// <summary>
    /// The previous frame number.
    /// </summary>
    public int PreviousFrame { get; }

    /// <summary>
    /// Creates new frame changed event arguments.
    /// </summary>
    /// <param name="frame">The new frame number.</param>
    /// <param name="previousFrame">The previous frame number.</param>
    public FrameChangedEventArgs(int frame, int previousFrame)
    {
        Frame = frame;
        PreviousFrame = previousFrame;
    }
}
