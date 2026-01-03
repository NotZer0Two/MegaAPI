namespace MegaAPI.API.Events.Arguments.Player;

using System;
using MegaAPI.API.Enums;
using MegaAPI.API.Events.Arguments.Interfaces;
using UnityEngine;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerOpeningMenuEventArgs : EventArgs, IDeniableEvent, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerOpeningMenuEventArgs"/> class.
    /// </summary>
    /// <param name="type">The ending collider.</param>
    public PlayerOpeningMenuEventArgs(MenuType type)
    {
        Type = type;
        IsAllowed = true;
    }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;

    /// <summary>
    /// Gets the type of the menu the player is trying to open.
    /// </summary>
    public MenuType Type { get; private set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
