namespace Blazemotion.Timeline;

/// <summary>
/// Provides spring animation utilities.
/// </summary>
public static class Spring
{
    /// <summary>
    /// Configuration for spring animations.
    /// </summary>
    public sealed record SpringConfig
    {
        /// <summary>
        /// The damping ratio (0 = no damping, 1 = critical damping, > 1 = overdamped).
        /// </summary>
        public double Damping { get; init; } = 1.0;

        /// <summary>
        /// The mass of the spring (affects inertia).
        /// </summary>
        public double Mass { get; init; } = 1.0;

        /// <summary>
        /// The stiffness of the spring (higher = faster animation).
        /// </summary>
        public double Stiffness { get; init; } = 100.0;

        /// <summary>
        /// The velocity at the start of the animation.
        /// </summary>
        public double Velocity { get; init; } = 0.0;

        /// <summary>
        /// The initial value of the spring.
        /// </summary>
        public double From { get; init; } = 0.0;

        /// <summary>
        /// The target value of the spring.
        /// </summary>
        public double To { get; init; } = 1.0;

        /// <summary>
        /// Creates a spring configuration with sensible defaults.
        /// </summary>
        public SpringConfig() { }
    }

    /// <summary>
    /// Calculates the value of a spring animation at a given time.
    /// </summary>
    /// <param name="time">The time elapsed since the start of the animation.</param>
    /// <param name="config">The spring configuration.</param>
    /// <returns>The spring value at the given time.</returns>
    public static double Calculate(double time, SpringConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        var displacement = config.From - config.To;
        var dampingRatio = config.Damping;
        var angularFreq = Math.Sqrt(config.Stiffness / config.Mass);
        var velocity = config.Velocity;

        if (dampingRatio < 1) // Underdamped
        {
            var dampedFreq = angularFreq * Math.Sqrt(1 - dampingRatio * dampingRatio);
            var r1 = -dampingRatio * angularFreq;
            var r2 = dampedFreq;
            
            var c1 = displacement;
            var c2 = (velocity - r1 * displacement) / r2;
            
            var exponential = Math.Exp(r1 * time);
            var cosComponent = c1 * Math.Cos(r2 * time);
            var sinComponent = c2 * Math.Sin(r2 * time);
            
            return config.To + exponential * (cosComponent + sinComponent);
        }
        else if (dampingRatio == 1) // Critically damped
        {
            var r = -angularFreq;
            var c1 = displacement;
            var c2 = velocity - r * displacement;
            
            return config.To + (c1 + c2 * time) * Math.Exp(r * time);
        }
        else // Overdamped
        {
            var dampedFreq = angularFreq * Math.Sqrt(dampingRatio * dampingRatio - 1);
            var r1 = -angularFreq * dampingRatio - dampedFreq;
            var r2 = -angularFreq * dampingRatio + dampedFreq;
            
            var c2 = (velocity - r1 * displacement) / (r2 - r1);
            var c1 = displacement - c2;
            
            return config.To + c1 * Math.Exp(r1 * time) + c2 * Math.Exp(r2 * time);
        }
    }

    /// <summary>
    /// Creates an easing function based on spring physics.
    /// </summary>
    /// <param name="config">The spring configuration.</param>
    /// <returns>An easing function that can be used with interpolation.</returns>
    public static Func<double, double> CreateEasing(SpringConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        // Estimate the duration of the spring animation
        var duration = EstimateDuration(config);
        
        return t =>
        {
            var time = t * duration;
            var value = Calculate(time, config);
            
            // Normalize to 0-1 range
            return (value - config.From) / (config.To - config.From);
        };
    }

    /// <summary>
    /// Estimates the duration of a spring animation until it settles.
    /// </summary>
    /// <param name="config">The spring configuration.</param>
    /// <returns>The estimated duration in seconds.</returns>
    public static double EstimateDuration(SpringConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        var dampingRatio = config.Damping;
        var angularFreq = Math.Sqrt(config.Stiffness / config.Mass);

        if (dampingRatio >= 1)
        {
            // For critical and overdamped systems, estimate based on exponential decay
            return 4.0 / (dampingRatio * angularFreq);
        }
        else
        {
            // For underdamped systems, consider both exponential decay and oscillations
            var settlingTime = 4.0 / (dampingRatio * angularFreq);
            var dampedFreq = angularFreq * Math.Sqrt(1 - dampingRatio * dampingRatio);
            var oscillationPeriod = 2 * Math.PI / dampedFreq;
            
            // Ensure we capture enough oscillations
            return Math.Max(settlingTime, oscillationPeriod * 4);
        }
    }

    /// <summary>
    /// Predefined spring configurations for common use cases.
    /// </summary>
    public static class Presets
    {
        /// <summary>
        /// A gentle spring with smooth motion.
        /// </summary>
        public static SpringConfig Gentle => new() { Damping = 1.2, Stiffness = 120, Mass = 1.0 };

        /// <summary>
        /// A wobbly spring with some oscillation.
        /// </summary>
        public static SpringConfig Wobbly => new() { Damping = 0.7, Stiffness = 180, Mass = 1.0 };

        /// <summary>
        /// A stiff spring with quick motion.
        /// </summary>
        public static SpringConfig Stiff => new() { Damping = 1.0, Stiffness = 200, Mass = 0.8 };

        /// <summary>
        /// A slow spring with extended motion.
        /// </summary>
        public static SpringConfig Slow => new() { Damping = 1.0, Stiffness = 60, Mass = 1.2 };

        /// <summary>
        /// A bouncy spring with noticeable oscillation.
        /// </summary>
        public static SpringConfig Bouncy => new() { Damping = 0.4, Stiffness = 150, Mass = 1.0 };
    }
}
