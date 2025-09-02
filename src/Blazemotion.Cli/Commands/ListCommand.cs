using Blazemotion.Internals;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.CommandLine;

namespace Blazemotion.Cli.Commands;

/// <summary>
/// Command to list available compositions.
/// </summary>
public class ListCommand : ICliCommand
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ListCommand> _logger;

    public ListCommand(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _logger = serviceProvider.GetRequiredService<ILogger<ListCommand>>();
    }

    public Command CreateCommand()
    {
        var command = new Command("list", "List all available video compositions");
        
        var formatOption = new Option<string>(
            name: "--format",
            description: "Output format: table, json, csv",
            getDefaultValue: () => "table");
        
        var verboseOption = new Option<bool>(
            name: "--verbose",
            description: "Include detailed information");

        command.AddOption(formatOption);
        command.AddOption(verboseOption);
        
        command.SetHandler(ExecuteAsync, formatOption, verboseOption);
        
        return command;
    }

    private async Task<int> ExecuteAsync(string format, bool verbose)
    {
        try
        {
            _logger.LogInformation("Listing available compositions...");

            var registry = _serviceProvider.GetService<ICompositionRegistry>();
            if (registry == null)
            {
                _logger.LogError("Composition registry not available. Ensure compositions are properly registered.");
                return 1;
            }

            var compositions = registry.Compositions;
            
            if (!compositions.Any())
            {
                Console.WriteLine("No compositions found.");
                return 0;
            }

            switch (format.ToLowerInvariant())
            {
                case "json":
                    await OutputAsJsonAsync(compositions, verbose);
                    break;
                case "csv":
                    await OutputAsCsvAsync(compositions, verbose);
                    break;
                case "table":
                default:
                    await OutputAsTableAsync(compositions, verbose);
                    break;
            }

            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list compositions");
            return 1;
        }
    }

    private async Task OutputAsTableAsync(IReadOnlyList<dynamic> compositions, bool verbose)
    {
        Console.WriteLine();
        Console.WriteLine("Available Compositions:");
        Console.WriteLine(new string('=', 50));

        foreach (var composition in compositions)
        {
            Console.WriteLine($"Name: {composition.Name}");
            Console.WriteLine($"  Size: {composition.VideoConfig.Width}x{composition.VideoConfig.Height}");
            Console.WriteLine($"  FPS: {composition.VideoConfig.Fps}");
            Console.WriteLine($"  Duration: {composition.VideoConfig.DurationInFrames} frames ({composition.VideoConfig.Duration:mm\\:ss\\.ff})");
            
            if (verbose)
            {
                Console.WriteLine($"  Background: {composition.Background}");
                Console.WriteLine($"  Current Frame: {composition.GetCurrentFrame()}");
            }
            
            Console.WriteLine();
        }

        await Task.CompletedTask;
    }

    private async Task OutputAsJsonAsync(IReadOnlyList<dynamic> compositions, bool verbose)
    {
        var output = compositions.Select(c => new
        {
            Name = c.Name,
            Width = c.VideoConfig.Width,
            Height = c.VideoConfig.Height,
            Fps = c.VideoConfig.Fps,
            DurationInFrames = c.VideoConfig.DurationInFrames,
            Duration = c.VideoConfig.Duration.ToString(@"mm\:ss\.ff"),
            Background = verbose ? c.Background : null,
            CurrentFrame = verbose ? c.GetCurrentFrame() : (int?)null
        }).ToList();

        var json = System.Text.Json.JsonSerializer.Serialize(output, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });

        Console.WriteLine(json);
        await Task.CompletedTask;
    }

    private async Task OutputAsCsvAsync(IReadOnlyList<dynamic> compositions, bool verbose)
    {
        var headers = verbose 
            ? "Name,Width,Height,Fps,DurationInFrames,Duration,Background,CurrentFrame"
            : "Name,Width,Height,Fps,DurationInFrames,Duration";
        
        Console.WriteLine(headers);

        foreach (var composition in compositions)
        {
            var line = verbose
                ? $"{composition.Name},{composition.VideoConfig.Width},{composition.VideoConfig.Height}," +
                  $"{composition.VideoConfig.Fps},{composition.VideoConfig.DurationInFrames}," +
                  $"{composition.VideoConfig.Duration:mm\\:ss\\.ff},{composition.Background},{composition.GetCurrentFrame()}"
                : $"{composition.Name},{composition.VideoConfig.Width},{composition.VideoConfig.Height}," +
                  $"{composition.VideoConfig.Fps},{composition.VideoConfig.DurationInFrames}," +
                  $"{composition.VideoConfig.Duration:mm\\:ss\\.ff}";
            
            Console.WriteLine(line);
        }

        await Task.CompletedTask;
    }
}
