namespace Blazemotion.Timeline;

/// <summary>
/// Provides easing functions for animations.
/// </summary>
public static class Easing
{
    /// <summary>
    /// Linear easing function (no easing).
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double Linear(double t) => t;

    /// <summary>
    /// Ease in using a quadratic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInQuad(double t) => t * t;

    /// <summary>
    /// Ease out using a quadratic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseOutQuad(double t) => 1 - (1 - t) * (1 - t);

    /// <summary>
    /// Ease in and out using a quadratic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInOutQuad(double t) =>
        t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;

    /// <summary>
    /// Ease in using a cubic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInCubic(double t) => t * t * t;

    /// <summary>
    /// Ease out using a cubic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseOutCubic(double t) => 1 - Math.Pow(1 - t, 3);

    /// <summary>
    /// Ease in and out using a cubic function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInOutCubic(double t) =>
        t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;

    /// <summary>
    /// Ease in using a sine function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInSine(double t) => 1 - Math.Cos(t * Math.PI / 2);

    /// <summary>
    /// Ease out using a sine function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseOutSine(double t) => Math.Sin(t * Math.PI / 2);

    /// <summary>
    /// Ease in and out using a sine function.
    /// </summary>
    /// <param name="t">The input value (0 to 1).</param>
    /// <returns>The eased output value.</returns>
    public static double EaseInOutSine(double t) => -(Math.Cos(Math.PI * t) - 1) / 2;

    /// <summary>
    /// Creates a cubic bezier easing function.
    /// </summary>
    /// <param name="x1">First control point X coordinate.</param>
    /// <param name="y1">First control point Y coordinate.</param>
    /// <param name="x2">Second control point X coordinate.</param>
    /// <param name="y2">Second control point Y coordinate.</param>
    /// <returns>An easing function.</returns>
    public static Func<double, double> CubicBezier(double x1, double y1, double x2, double y2)
    {
        return t => CubicBezierFunction(t, x1, y1, x2, y2);
    }

    private static double CubicBezierFunction(double t, double x1, double y1, double x2, double y2)
    {
        // Use Newton-Raphson method to solve for t given x
        var x = t;
        var currentT = t;
        
        for (int i = 0; i < 10; i++)
        {
            var currentX = CubicBezierX(currentT, x1, x2);
            var dx = currentX - x;
            
            if (Math.Abs(dx) < 1e-6) break;
            
            var derivative = CubicBezierDerivative(currentT, x1, x2);
            if (Math.Abs(derivative) < 1e-6) break;
            
            currentT -= dx / derivative;
        }
        
        return CubicBezierY(currentT, y1, y2);
    }

    private static double CubicBezierX(double t, double x1, double x2) =>
        3 * (1 - t) * (1 - t) * t * x1 + 3 * (1 - t) * t * t * x2 + t * t * t;

    private static double CubicBezierY(double t, double y1, double y2) =>
        3 * (1 - t) * (1 - t) * t * y1 + 3 * (1 - t) * t * t * y2 + t * t * t;

    private static double CubicBezierDerivative(double t, double x1, double x2) =>
        3 * (1 - t) * (1 - t) * x1 + 6 * (1 - t) * t * (x2 - x1) + 3 * t * t * (1 - x2);
}
