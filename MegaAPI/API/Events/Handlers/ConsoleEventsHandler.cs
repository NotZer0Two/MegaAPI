namespace MegaAPI.API.Events.Handlers;

using MegaAPI.API.Events.Arguments.Console;

/// <summary>
/// Handles all events related to the console.
/// </summary>
public static partial class ConsoleEventsHandler
{
    /// <summary>
    /// Gets called when <b>any</b> message gets added to the console.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the console adds the string.
    /// </remarks>
    public static event MikEventsHandler<ConsoleAddingLineEventArgs> AddingLine;

    /// <summary>
    /// Gets called when <b>any</b> command gets executed to the console.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the console process the command.
    /// </remarks>
    public static event MikEventsHandler<ConsoleExecutingCommandEventArgs> ExecutingCommand;

    /// <summary>
    /// Called before sending a cassie message.
    /// </summary>
    /// <param name="ev">The <see cref="ConsoleAddingLineEventArgs" /> instance.</param>
    public static void OnAddingLine(ConsoleAddingLineEventArgs ev) => AddingLine?.Invoke(ev);

    /// <summary>
    /// Called before sending a cassie message.
    /// </summary>
    /// <param name="ev">The <see cref="ConsoleAddingLineEventArgs" /> instance.</param>
    public static void OnExecutingCommand(ConsoleExecutingCommandEventArgs ev) => ExecutingCommand?.Invoke(ev);
}
