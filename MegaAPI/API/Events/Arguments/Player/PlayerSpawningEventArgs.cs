namespace MegaAPI.API.Events.Arguments.Player;

using System;
using MegaAPI.API.Events.Arguments.Interfaces;
using UnityEngine;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerSpawningEventArgs : EventArgs, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerSpawningEventArgs"/> class.
    /// </summary>
    public PlayerSpawningEventArgs()
    {
    }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;
}
