using Blazemotion;
using Blazemotion.Cli.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.CommandLine;

var builder = Host.CreateApplicationBuilder(args);

// Configure services
builder.Services.AddBlazemotionCore();
builder.Services.AddLogging(configure => configure.AddConsole());

var host = builder.Build();

// Create root command
var rootCommand = new RootCommand("Blazemotion CLI - Render video compositions from Blazor components")
{
    Name = "blazemotion"
};

// Add commands
var listCommand = new ListCommand(host.Services);
var renderCommand = new RenderCommand(host.Services);
var screenshotCommand = new ScreenshotCommand(host.Services);

rootCommand.AddCommand(listCommand.CreateCommand());
rootCommand.AddCommand(renderCommand.CreateCommand());
rootCommand.AddCommand(screenshotCommand.CreateCommand());

// Execute
return await rootCommand.InvokeAsync(args);
