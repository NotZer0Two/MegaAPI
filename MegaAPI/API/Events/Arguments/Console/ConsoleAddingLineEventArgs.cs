namespace MegaAPI.API.Events.Arguments.Console;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class ConsoleAddingLineEventArgs : EventArgs, IDeniableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsoleAddingLineEventArgs"/> class.
    /// </summary>
    /// <param name="line">The line to display.</param>
    public ConsoleAddingLineEventArgs(string line)
    {
        Line = line;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets or sets the line to display.
    /// </summary>
    public string Line { get; set; }

    /// <inheritdoc/>
    public bool IsAllowed { get; set; }
}
