namespace MegaAPI.API.Events.Arguments.Player;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;
using UnityEngine;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerDyingEventArgs : EventArgs, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerDyingEventArgs"/> class.
    /// </summary>
    public PlayerDyingEventArgs()
    {
    }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;
}
