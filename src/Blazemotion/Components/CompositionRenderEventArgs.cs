using Blazemotion.Timeline;

namespace Blazemotion.Components;

/// <summary>
/// Event arguments for composition render events.
/// </summary>
public class CompositionRenderEventArgs
{
    /// <summary>
    /// The name of the composition.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The current frame being rendered.
    /// </summary>
    public int Frame { get; }

    /// <summary>
    /// The video configuration.
    /// </summary>
    public VideoConfig VideoConfig { get; }

    /// <summary>
    /// Creates new composition render event arguments.
    /// </summary>
    public CompositionRenderEventArgs(string name, int frame, VideoConfig videoConfig)
    {
        Name = name;
        Frame = frame;
        VideoConfig = videoConfig;
    }
}
