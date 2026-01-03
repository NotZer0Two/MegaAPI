namespace MegaAPI.API.Events.Arguments.Player;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;
using UnityEngine;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerReachingCheckpointEventArgs : EventArgs, IDeniableEvent, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerReachingCheckpointEventArgs"/> class.
    /// </summary>
    /// <param name="collider">The ending collider.</param>
    public PlayerReachingCheckpointEventArgs(Collider collider)
    {
        Collider = collider;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets the ending collider.
    /// </summary>
    public Collider Collider { get; private set; }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
