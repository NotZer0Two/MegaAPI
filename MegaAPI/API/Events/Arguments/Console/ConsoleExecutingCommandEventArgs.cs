namespace MegaAPI.API.Events.Arguments.Console;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.ExecutingCommand"/> event.
/// </summary>
public class ConsoleExecutingCommandEventArgs : EventArgs, IDeniableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsoleExecutingCommandEventArgs"/> class.
    /// </summary>
    /// <param name="command">The command the user is trying to run.</param>
    /// <param name="arguments">The arguments the user is inputting.</param>
    public ConsoleExecutingCommandEventArgs(string command, string[] arguments)
    {
        Command = command;
        Arguments = arguments;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets or sets the command to run.
    /// </summary>
    public string Command { get; set; }

    /// <summary>
    /// Gets or sets the arguments to use.
    /// </summary>
    public string[] Arguments { get; set; }

    /// <inheritdoc/>
    public bool IsAllowed { get; set; }
}
