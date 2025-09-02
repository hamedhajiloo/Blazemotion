using System.CommandLine;

namespace Blazemotion.Cli.Commands;

/// <summary>
/// Interface for CLI commands.
/// </summary>
public interface ICliCommand
{
    /// <summary>
    /// Creates the command.
    /// </summary>
    /// <returns>The command instance.</returns>
    Command CreateCommand();
}
