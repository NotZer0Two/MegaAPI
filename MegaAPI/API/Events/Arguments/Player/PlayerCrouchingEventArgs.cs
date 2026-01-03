namespace MegaAPI.API.Events.Arguments.Player;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;
using UnityEngine;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerCrouchingEventArgs : EventArgs, IDeniableEvent, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerCrouchingEventArgs"/> class.
    /// </summary>
    public PlayerCrouchingEventArgs()
    {
        IsAllowed = true;
    }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
