namespace MegaAPI.API.Events.Arguments.Interfaces;

/// <summary>
/// Represents an event that is related to a player.
/// </summary>
public interface IPlayerEvents
{
    /// <summary>
    /// Gets the player that invoked the event.
    /// </summary>
    public API.Player Player { get; }
}
