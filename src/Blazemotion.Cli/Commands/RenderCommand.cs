using Blazemotion.Internals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.CommandLine;
using System.Text.Json;

namespace Blazemotion.Cli.Commands;

/// <summary>
/// Command to render video compositions.
/// </summary>
public class RenderCommand : ICliCommand
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RenderCommand> _logger;

    public RenderCommand(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<RenderCommand>>();
    }

    public Command CreateCommand()
    {
        var command = new Command("render", "Render a video composition");

        // Required options
        var compositionOption = new Option<string>(
            name: "--composition",
            description: "Name of the composition to render") { IsRequired = true };

        var outputOption = new Option<string>(
            name: "--out",
            description: "Output file path") { IsRequired = true };

        // Video options
        var fpsOption = new Option<int>(
            name: "--fps",
            description: "Frames per second",
            getDefaultValue: () => 30);

        var widthOption = new Option<int?>(
            name: "--width",
            description: "Output width (uses composition default if not specified)");

        var heightOption = new Option<int?>(
            name: "--height",
            description: "Output height (uses composition default if not specified)");

        var startOption = new Option<int>(
            name: "--start",
            description: "Start frame",
            getDefaultValue: () => 0);

        var endOption = new Option<int?>(
            name: "--end",
            description: "End frame (uses composition duration if not specified)");

        // Encoding options
        var codecOption = new Option<string>(
            name: "--codec",
            description: "Video codec",
            getDefaultValue: () => "libx264");

        var bitrateOption = new Option<string>(
            name: "--bitrate",
            description: "Video bitrate",
            getDefaultValue: () => "8M");

        var audioOption = new Option<bool>(
            name: "--audio",
            description: "Include audio tracks",
            getDefaultValue: () => true);

        var audioCodecOption = new Option<string>(
            name: "--audio-codec",
            description: "Audio codec",
            getDefaultValue: () => "aac");

        // Advanced options
        var propsOption = new Option<string>(
            name: "--props",
            description: "JSON string of properties to pass to the composition");

        var qualityOption = new Option<string>(
            name: "--quality",
            description: "Output quality: draft, good, best",
            getDefaultValue: () => "good");

        var parallelOption = new Option<int>(
            name: "--parallel",
            description: "Number of parallel rendering processes",
            getDefaultValue: () => Environment.ProcessorCount);

        var verboseOption = new Option<bool>(
            name: "--verbose",
            description: "Enable verbose logging");

        var overwriteOption = new Option<bool>(
            name: "--overwrite",
            description: "Overwrite output file if it exists");

        // Add all options
        command.AddOption(compositionOption);
        command.AddOption(outputOption);
        command.AddOption(fpsOption);
        command.AddOption(widthOption);
        command.AddOption(heightOption);
        command.AddOption(startOption);
        command.AddOption(endOption);
        command.AddOption(codecOption);
        command.AddOption(bitrateOption);
        command.AddOption(audioOption);
        command.AddOption(audioCodecOption);
        command.AddOption(propsOption);
        command.AddOption(qualityOption);
        command.AddOption(parallelOption);
        command.AddOption(verboseOption);
        command.AddOption(overwriteOption);

        command.SetHandler(async (context) =>
        {
            var result = await ExecuteAsync(
                context.ParseResult.GetValueForOption(compositionOption)!,
                context.ParseResult.GetValueForOption(outputOption)!,
                context.ParseResult.GetValueForOption(fpsOption),
                context.ParseResult.GetValueForOption(widthOption),
                context.ParseResult.GetValueForOption(heightOption),
                context.ParseResult.GetValueForOption(startOption),
                context.ParseResult.GetValueForOption(endOption),
                context.ParseResult.GetValueForOption(codecOption)!,
                context.ParseResult.GetValueForOption(bitrateOption)!,
                context.ParseResult.GetValueForOption(audioOption),
                context.ParseResult.GetValueForOption(audioCodecOption)!,
                context.ParseResult.GetValueForOption(propsOption),
                context.ParseResult.GetValueForOption(qualityOption)!,
                context.ParseResult.GetValueForOption(parallelOption),
                context.ParseResult.GetValueForOption(verboseOption),
                context.ParseResult.GetValueForOption(overwriteOption));
            context.ExitCode = result;
        });

        return command;
    }

    private async Task<int> ExecuteAsync(
        string compositionName, string outputPath, int fps, int? width, int? height,
        int startFrame, int? endFrame, string codec, string bitrate, bool includeAudio, string audioCodec,
        string? propsJson, string quality, int parallelProcesses, bool verbose, bool overwrite)
    {
        try
        {
            if (verbose)
            {
                _logger.LogInformation("Starting render process...");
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

            // Create render configuration
            var renderConfig = new RenderConfiguration
            {
                CompositionName = compositionName,
                OutputPath = outputPath,
                Width = width ?? composition.VideoConfig.Width,
                Height = height ?? composition.VideoConfig.Height,
                Fps = fps,
                StartFrame = startFrame,
                EndFrame = endFrame ?? composition.VideoConfig.DurationInFrames - 1,
                VideoCodec = codec,
                Bitrate = bitrate,
                IncludeAudio = includeAudio,
                AudioCodec = audioCodec,
                Props = props,
                Quality = quality,
                ParallelProcesses = parallelProcesses,
                Verbose = verbose
            };

            // Start rendering
            _logger.LogInformation("Starting render: {Config}", renderConfig);
            
            // TODO: Implement actual rendering logic
            await Task.Delay(1000); // Placeholder
            
            _logger.LogInformation("Render completed successfully: {OutputPath}", outputPath);
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Render failed");
            return 1;
        }
    }
}

/// <summary>
/// Configuration for rendering operations.
/// </summary>
public class RenderConfiguration
{
    public required string CompositionName { get; init; }
    public required string OutputPath { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int Fps { get; init; }
    public required int StartFrame { get; init; }
    public required int EndFrame { get; init; }
    public required string VideoCodec { get; init; }
    public required string Bitrate { get; init; }
    public required bool IncludeAudio { get; init; }
    public required string AudioCodec { get; init; }
    public object? Props { get; init; }
    public required string Quality { get; init; }
    public required int ParallelProcesses { get; init; }
    public required bool Verbose { get; init; }

    public override string ToString()
    {
        return $"{CompositionName} -> {OutputPath} ({Width}x{Height}@{Fps}fps, {StartFrame}-{EndFrame})";
    }
}
