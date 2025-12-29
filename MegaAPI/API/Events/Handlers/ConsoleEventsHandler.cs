namespace MegaAPI.API.Events.Handlers;

/// <summary>
/// Handles all events related to the console.
/// </summary>
public static partial class ConsoleEvents
{
    /// <summary>
    /// Gets called when <b>any</b> message gets added to the console.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the console adds the string.
    /// </remarks>
    public static event MikEventsHandler<ObjectiveCompletingBaseEventArgs>? Completing;
}
