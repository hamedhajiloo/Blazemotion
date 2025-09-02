namespace Blazemotion.Timeline;

/// <summary>
/// Provides interpolation utilities for animations.
/// </summary>
public static class Interpolate
{
    /// <summary>
    /// Interpolates a value within input and output ranges using linear interpolation.
    /// </summary>
    /// <param name="input">The input value to interpolate.</param>
    /// <param name="inputRange">The input range array (must have at least 2 values).</param>
    /// <param name="outputRange">The output range array (must have same length as inputRange).</param>
    /// <param name="easing">The easing function to apply (optional, defaults to linear).</param>
    /// <param name="clamp">How to clamp values outside the input range.</param>
    /// <returns>The interpolated value.</returns>
    public static double Value(
        double input,
        double[] inputRange,
        double[] outputRange,
        Func<double, double>? easing = null,
        Clamp clamp = Clamp.Both)
    {
        if (inputRange == null)
            throw new ArgumentNullException(nameof(inputRange));
        if (outputRange == null)
            throw new ArgumentNullException(nameof(outputRange));
        if (inputRange.Length < 2)
            throw new ArgumentException("Input range must have at least 2 values.", nameof(inputRange));
        if (inputRange.Length != outputRange.Length)
            throw new ArgumentException("Input and output ranges must have the same length.", nameof(outputRange));

        easing ??= Easing.Linear;

        // Handle clamping
        if (clamp is Clamp.Both or Clamp.Left && input <= inputRange[0])
            return outputRange[0];
        if (clamp is Clamp.Both or Clamp.Right && input >= inputRange[^1])
            return outputRange[^1];

        // Find the appropriate segment
        int segmentIndex = 0;
        for (int i = 0; i < inputRange.Length - 1; i++)
        {
            if (input >= inputRange[i] && input <= inputRange[i + 1])
            {
                segmentIndex = i;
                break;
            }
        }

        // If we're past the last segment, use the last one for extrapolation
        if (input > inputRange[^1])
            segmentIndex = inputRange.Length - 2;

        var segmentStart = inputRange[segmentIndex];
        var segmentEnd = inputRange[segmentIndex + 1];
        var outputStart = outputRange[segmentIndex];
        var outputEnd = outputRange[segmentIndex + 1];

        // Calculate the normalized position within the segment (0 to 1)
        var t = (input - segmentStart) / (segmentEnd - segmentStart);

        // Apply easing
        var easedT = easing(t);

        // Interpolate within the segment
        return outputStart + (outputEnd - outputStart) * easedT;
    }

    /// <summary>
    /// Interpolates a value with a simple two-point linear interpolation.
    /// </summary>
    /// <param name="input">The input value to interpolate.</param>
    /// <param name="inputStart">The start of the input range.</param>
    /// <param name="inputEnd">The end of the input range.</param>
    /// <param name="outputStart">The start of the output range.</param>
    /// <param name="outputEnd">The end of the output range.</param>
    /// <param name="easing">The easing function to apply (optional, defaults to linear).</param>
    /// <param name="clamp">How to clamp values outside the input range.</param>
    /// <returns>The interpolated value.</returns>
    public static double Value(
        double input,
        double inputStart,
        double inputEnd,
        double outputStart,
        double outputEnd,
        Func<double, double>? easing = null,
        Clamp clamp = Clamp.Both)
    {
        return Value(
            input,
            [inputStart, inputEnd],
            [outputStart, outputEnd],
            easing,
            clamp);
    }

    /// <summary>
    /// Interpolates colors between two RGBA values.
    /// </summary>
    /// <param name="input">The input value to interpolate.</param>
    /// <param name="inputStart">The start of the input range.</param>
    /// <param name="inputEnd">The end of the input range.</param>
    /// <param name="colorStart">The starting color as a hex string (e.g., "#FF0000").</param>
    /// <param name="colorEnd">The ending color as a hex string (e.g., "#00FF00").</param>
    /// <param name="easing">The easing function to apply (optional, defaults to linear).</param>
    /// <param name="clamp">How to clamp values outside the input range.</param>
    /// <returns>The interpolated color as a hex string.</returns>
    public static string Color(
        double input,
        double inputStart,
        double inputEnd,
        string colorStart,
        string colorEnd,
        Func<double, double>? easing = null,
        Clamp clamp = Clamp.Both)
    {
        var (r1, g1, b1, a1) = ParseColor(colorStart);
        var (r2, g2, b2, a2) = ParseColor(colorEnd);

        var t = Value(input, inputStart, inputEnd, 0, 1, easing, clamp);

        var r = (byte)Math.Round(r1 + (r2 - r1) * t);
        var g = (byte)Math.Round(g1 + (g2 - g1) * t);
        var b = (byte)Math.Round(b1 + (b2 - b1) * t);
        var a = (byte)Math.Round(a1 + (a2 - a1) * t);

        return a == 255 ? $"#{r:X2}{g:X2}{b:X2}" : $"#{r:X2}{g:X2}{b:X2}{a:X2}";
    }

    private static (byte r, byte g, byte b, byte a) ParseColor(string color)
    {
        if (string.IsNullOrEmpty(color) || !color.StartsWith('#'))
            throw new ArgumentException("Color must be a hex string starting with #", nameof(color));

        var hex = color[1..];
        
        return hex.Length switch
        {
            3 => (
                (byte)(Convert.ToInt32(hex[0..1], 16) * 17), // Short hex, double each digit
                (byte)(Convert.ToInt32(hex[1..2], 16) * 17),
                (byte)(Convert.ToInt32(hex[2..3], 16) * 17),
                255
            ),
            6 => (
                Convert.ToByte(hex[0..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16),
                255
            ),
            8 => (
                Convert.ToByte(hex[0..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16),
                Convert.ToByte(hex[6..8], 16)
            ),
            _ => throw new ArgumentException("Color hex string must be 3, 6, or 8 characters long", nameof(color))
        };
    }
}
