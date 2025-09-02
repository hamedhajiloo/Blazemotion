using Blazemotion.Internals;
using Microsoft.Extensions.DependencyInjection;

namespace Blazemotion;

/// <summary>
/// Extension methods for configuring Blazemotion services.
/// </summary>
public static class BlazomotionServiceCollectionExtensions
{
    /// <summary>
    /// Adds Blazemotion services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddBlazemotionCore(this IServiceCollection services)
    {
        services.AddSingleton<ICompositionRegistry, CompositionRegistry>();
        
        return services;
    }

    /// <summary>
    /// Adds Blazemotion services with custom configuration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Configuration action.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddBlazemotionCore(this IServiceCollection services, Action<BlazomotionOptions> configure)
    {
        var options = new BlazomotionOptions();
        configure(options);
        
        services.AddSingleton(options);
        services.AddSingleton<ICompositionRegistry, CompositionRegistry>();
        
        return services;
    }
}

/// <summary>
/// Configuration options for Blazemotion.
/// </summary>
public sealed class BlazomotionOptions
{
    /// <summary>
    /// The default video configuration to use for compositions.
    /// </summary>
    public BlazomotionVideoDefaults VideoDefaults { get; set; } = new();

    /// <summary>
    /// Rendering options.
    /// </summary>
    public BlazomotionRenderingOptions Rendering { get; set; } = new();

    /// <summary>
    /// Whether to enable performance logging.
    /// </summary>
    public bool EnablePerformanceLogging { get; set; } = false;
}

/// <summary>
/// Default video configuration settings.
/// </summary>
public sealed class BlazomotionVideoDefaults
{
    /// <summary>
    /// Default width in pixels.
    /// </summary>
    public int Width { get; set; } = 1920;

    /// <summary>
    /// Default height in pixels.
    /// </summary>
    public int Height { get; set; } = 1080;

    /// <summary>
    /// Default frames per second.
    /// </summary>
    public int Fps { get; set; } = 30;

    /// <summary>
    /// Default duration in frames.
    /// </summary>
    public int DurationInFrames { get; set; } = 30;

    /// <summary>
    /// Default background color.
    /// </summary>
    public string Background { get; set; } = "#000000";
}

/// <summary>
/// Rendering configuration options.
/// </summary>
public sealed class BlazomotionRenderingOptions
{
    /// <summary>
    /// Whether to enable server-side rendering with FFmpeg.
    /// </summary>
    public bool EnableServerRendering { get; set; } = true;

    /// <summary>
    /// Whether to enable browser-based rendering.
    /// </summary>
    public bool EnableBrowserRendering { get; set; } = true;

    /// <summary>
    /// The path to the FFmpeg executable (if not in PATH).
    /// </summary>
    public string? FfmpegPath { get; set; }

    /// <summary>
    /// The path to the FFprobe executable (if not in PATH).
    /// </summary>
    public string? FfprobePath { get; set; }

    /// <summary>
    /// Maximum number of concurrent rendering jobs.
    /// </summary>
    public int MaxConcurrentJobs { get; set; } = Environment.ProcessorCount;

    /// <summary>
    /// Default output format for rendered videos.
    /// </summary>
    public string DefaultOutputFormat { get; set; } = "mp4";

    /// <summary>
    /// Default video codec.
    /// </summary>
    public string DefaultVideoCodec { get; set; } = "libx264";

    /// <summary>
    /// Default audio codec.
    /// </summary>
    public string DefaultAudioCodec { get; set; } = "aac";

    /// <summary>
    /// Default bitrate for video rendering.
    /// </summary>
    public string DefaultBitrate { get; set; } = "8M";
}
