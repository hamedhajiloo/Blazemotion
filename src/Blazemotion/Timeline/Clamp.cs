namespace Blazemotion.Timeline;

/// <summary>
/// Defines how values should be clamped when they fall outside the interpolation range.
/// </summary>
public enum Clamp
{
    /// <summary>
    /// Clamp values on both ends of the range.
    /// </summary>
    Both,

    /// <summary>
    /// Clamp values only at the left (beginning) of the range.
    /// </summary>
    Left,

    /// <summary>
    /// Clamp values only at the right (end) of the range.
    /// </summary>
    Right,

    /// <summary>
    /// Do not clamp values, allow extrapolation.
    /// </summary>
    None
}
