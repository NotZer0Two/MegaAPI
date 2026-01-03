using MegaAPI.API.Events.Arguments.Interfaces;

namespace MegaAPI.API.Events.Arguments.Player;

using System;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ConsoleEventsHandler.AddingLine"/> event.
/// </summary>
public class PlayerChangingFOVEventArgs : EventArgs, IPlayerEvents
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerChangingFOVEventArgs"/> class.
    /// </summary>
    /// <param name="fov">The new fov value.</param>
    public PlayerChangingFOVEventArgs(float fov)
    {
        NewFOV = fov;
    }

    /// <summary>
    /// Gets or sets the new FOV.
    /// </summary>
    public float NewFOV { get; set; }

    /// <inheritdoc />
    public API.Player Player => API.Player.Instance;
}
