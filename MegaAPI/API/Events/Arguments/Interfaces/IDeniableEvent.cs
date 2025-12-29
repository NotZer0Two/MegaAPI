namespace MegaAPI.API.Events.Arguments.Interfaces;

/// <summary>
/// Represents an event that can be cancelled.
/// </summary>
public interface IDeniableEvent
{
    /// <summary>
    /// Gets or sets a value indicating whether the event is allowed to run.
    /// </summary>
    public bool IsAllowed { get; set; }
}
