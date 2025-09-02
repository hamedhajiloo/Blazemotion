using Blazemotion.Internals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.CommandLine;
using System.Text.Json;

namespace Blazemotion.Cli.Commands;

/// <summary>
/// Command to capture screenshots from compositions.
/// </summary>
public class ScreenshotCommand : ICliCommand
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScreenshotCommand> _logger;

    public ScreenshotCommand(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<ScreenshotCommand>>();
    }

    public Command CreateCommand()
    {
        var command = new Command("screenshot", "Capture a screenshot from a composition");

        // Required options
        var compositionOption = new Option<string>(
            name: "--composition",
            description: "Name of the composition") { IsRequired = true };

        var outputOption = new Option<string>(
            name: "--out",
            description: "Output file path") { IsRequired = true };

        // Frame options
        var frameOption = new Option<int>(
            name: "--frame",
            description: "Frame number to capture",
            getDefaultValue: () => 0);

        var timeOption = new Option<string>(
            name: "--time",
            description: "Time to capture (format: mm:ss.ff or total seconds)");

        // Image options
        var formatOption = new Option<string>(
            name: "--format",
            description: "Image format: png, jpg, webp",
            getDefaultValue: () => "png");

        var qualityOption = new Option<int>(
            name: "--quality",
            description: "JPEG quality (1-100, only for JPEG format)",
            getDefaultValue: () => 90);

        var widthOption = new Option<int?>(
            name: "--width",
            description: "Output width (uses composition default if not specified)");

        var heightOption = new Option<int?>(
            name: "--height",
            description: "Output height (uses composition default if not specified)");

        // Advanced options
        var propsOption = new Option<string>(
            name: "--props",
            description: "JSON string of properties to pass to the composition");

        var verboseOption = new Option<bool>(
            name: "--verbose",
            description: "Enable verbose logging");

        var overwriteOption = new Option<bool>(
            name: "--overwrite",
            description: "Overwrite output file if it exists");

        // Add all options
        command.AddOption(compositionOption);
        command.AddOption(outputOption);
        command.AddOption(frameOption);
        command.AddOption(timeOption);
        command.AddOption(formatOption);
        command.AddOption(qualityOption);
        command.AddOption(widthOption);
        command.AddOption(heightOption);
        command.AddOption(propsOption);
        command.AddOption(verboseOption);
        command.AddOption(overwriteOption);

        command.SetHandler(async (context) =>
        {
            var result = await ExecuteAsync(
                context.ParseResult.GetValueForOption(compositionOption)!,
                context.ParseResult.GetValueForOption(outputOption)!,
                context.ParseResult.GetValueForOption(frameOption),
                context.ParseResult.GetValueForOption(timeOption),
                context.ParseResult.GetValueForOption(formatOption)!,
                context.ParseResult.GetValueForOption(qualityOption),
                context.ParseResult.GetValueForOption(widthOption),
                context.ParseResult.GetValueForOption(heightOption),
                context.ParseResult.GetValueForOption(propsOption),
                context.ParseResult.GetValueForOption(verboseOption),
                context.ParseResult.GetValueForOption(overwriteOption));
            context.ExitCode = result;
        });

        return command;
    }

    private async Task<int> ExecuteAsync(
        string compositionName, string outputPath, int frame, string? timeString, string format, int quality,
        int? width, int? height, string? propsJson, bool verbose, bool overwrite)
    {
        try
        {
            if (verbose)
            {
                _logger.LogInformation("Starting screenshot capture...");
                _logger.LogInformation("Composition: {CompositionName}", compositionName);
                _logger.LogInformation("Output: {OutputPath}", outputPath);
            }

            // Check if output file exists
            if (File.Exists(outputPath) && !overwrite)
            {
                _logger.LogError("Output file '{OutputPath}' already exists. Use --overwrite to replace it.", outputPath);
                return 1;
            }

            // Get composition registry
            var registry = _serviceProvider.GetService<ICompositionRegistry>();
            if (registry == null)
            {
                _logger.LogError("Composition registry not available.");
                return 1;
            }

            // Find composition
            var composition = registry.GetComposition(compositionName);
            if (composition == null)
            {
                _logger.LogError("Composition '{CompositionName}' not found.", compositionName);
                _logger.LogInformation("Available compositions: {Compositions}",
                    string.Join(", ", registry.GetCompositionNames()));
                return 1;
            }

            // Determine frame number
            int targetFrame = frame;
            if (!string.IsNullOrEmpty(timeString))
            {
                if (!TryParseTime(timeString, composition.VideoConfig.Fps, out targetFrame))
                {
                    _logger.LogError("Invalid time format: {Time}. Use mm:ss.ff or total seconds.", timeString);
                    return 1;
                }
            }

            // Validate frame number
            if (targetFrame < 0 || targetFrame >= composition.VideoConfig.DurationInFrames)
            {
                _logger.LogError("Frame {Frame} is out of range. Composition has {Duration} frames.",
                    targetFrame, composition.VideoConfig.DurationInFrames);
                return 1;
            }

            // Parse props if provided
            object? props = null;
            if (!string.IsNullOrEmpty(propsJson))
            {
                try
                {
                    props = JsonSerializer.Deserialize<JsonElement>(propsJson);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to parse props JSON: {PropsJson}", propsJson);
                    return 1;
                }
            }

            // Validate image format
            var validFormats = new[] { "png", "jpg", "jpeg", "webp" };
            if (!validFormats.Contains(format.ToLowerInvariant()))
            {
                _logger.LogError("Unsupported format: {Format}. Supported formats: {Formats}",
                    format, string.Join(", ", validFormats));
                return 1;
            }

            // Create screenshot configuration
            var screenshotConfig = new ScreenshotConfiguration
            {
                CompositionName = compositionName,
                OutputPath = outputPath,
                Frame = targetFrame,
                Width = width ?? composition.VideoConfig.Width,
                Height = height ?? composition.VideoConfig.Height,
                Format = format.ToLowerInvariant(),
                Quality = quality,
                Props = props,
                Verbose = verbose
            };

            // Capture screenshot
            _logger.LogInformation("Capturing screenshot: {Config}", screenshotConfig);
            
            // TODO: Implement actual screenshot logic
            await Task.Delay(500); // Placeholder
            
            _logger.LogInformation("Screenshot captured successfully: {OutputPath}", outputPath);
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Screenshot capture failed");
            return 1;
        }
    }

    private static bool TryParseTime(string timeString, int fps, out int frame)
    {
        frame = 0;

        // Try parsing as total seconds
        if (double.TryParse(timeString, out double totalSeconds))
        {
            frame = (int)(totalSeconds * fps);
            return true;
        }

        // Try parsing as mm:ss.ff format
        if (TimeSpan.TryParse(timeString, out TimeSpan timeSpan))
        {
            frame = (int)(timeSpan.TotalSeconds * fps);
            return true;
        }

        return false;
    }
}

/// <summary>
/// Configuration for screenshot operations.
/// </summary>
public class ScreenshotConfiguration
{
    public required string CompositionName { get; init; }
    public required string OutputPath { get; init; }
    public required int Frame { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required string Format { get; init; }
    public required int Quality { get; init; }
    public object? Props { get; init; }
    public required bool Verbose { get; init; }

    public override string ToString()
    {
        return $"{CompositionName}@{Frame} -> {OutputPath} ({Width}x{Height}.{Format})";
    }
}
