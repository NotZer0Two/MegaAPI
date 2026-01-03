namespace MegaAPI.API.Events.Handlers;

using MegaAPI.API.Events.Arguments.Player;

/// <summary>
/// Handles all events related to the player.
/// </summary>
public static partial class PlayerEventsHandler
{
    /// <summary>
    /// Gets called when the player updates the FOV.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the FOV gets changed.
    /// </remarks>
    public static event MikEventsHandler<PlayerChangingFOVEventArgs> PlayerChangingFov;

    /// <summary>
    /// Gets called when the player crouches.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the player crouches.
    /// </remarks>
    public static event MikEventsHandler<PlayerCrouchingEventArgs> PlayerCrouching;

    /// <summary>
    /// Gets called when the player dashes.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the player dashes.
    /// </remarks>
    public static event MikEventsHandler<PlayerDashingEventArgs> PlayerDashing;

    /// <summary>
    /// Gets called when the player dies.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the death is processed.
    /// </remarks>
    public static event MikEventsHandler<PlayerDyingEventArgs> PlayerDying;

    /// <summary>
    /// Gets called when the player ends the level.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the level is finished.
    /// </remarks>
    public static event MikEventsHandler<PlayerEndingLevelEventArgs> PlayerEndingLevel;

    /// <summary>
    /// Gets called when the player jumps.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the player jumps.
    /// </remarks>
    public static event MikEventsHandler<PlayerJumpingEventArgs> PlayerJumping;

    /// <summary>
    /// Gets called when the player toggles noclip.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> noclip is toggled.
    /// </remarks>
    public static event MikEventsHandler<PlayerNoClippingEventArgs> PlayerNoClipping;

    /// <summary>
    /// Gets called when the player opens a menu.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the menu is opened.
    /// </remarks>
    public static event MikEventsHandler<PlayerOpeningMenuEventArgs> PlayerOpeningMenu;

    /// <summary>
    /// Gets called when the player reaches a checkpoint.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the checkpoint is reached.
    /// </remarks>
    public static event MikEventsHandler<PlayerReachingCheckpointEventArgs> PlayerReachingCheckpoint;

    /// <summary>
    /// Gets called when the player spawns.
    /// </summary>
    /// <remarks>
    /// This event is called <b>before</b> the player spawn is finalized.
    /// </remarks>
    public static event MikEventsHandler<PlayerSpawningEventArgs> PlayerSpawning;

    /// <summary>
    /// Called before changing the FOV.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerChangingFOVEventArgs" /> instance.</param>
    public static void OnPlayerChangingFov(PlayerChangingFOVEventArgs ev) =>
        PlayerChangingFov?.Invoke(ev);

    /// <summary>
    /// Called before the player crouches.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerCrouchingEventArgs" /> instance.</param>
    public static void OnPlayerCrouching(PlayerCrouchingEventArgs ev) =>
        PlayerCrouching?.Invoke(ev);

    /// <summary>
    /// Called before the player dashes.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerDashingEventArgs" /> instance.</param>
    public static void OnPlayerDashing(PlayerDashingEventArgs ev) =>
        PlayerDashing?.Invoke(ev);

    /// <summary>
    /// Called before the player dies.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerDyingEventArgs" /> instance.</param>
    public static void OnPlayerDying(PlayerDyingEventArgs ev) =>
        PlayerDying?.Invoke(ev);

    /// <summary>
    /// Called before the player ends the level.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerEndingLevelEventArgs" /> instance.</param>
    public static void OnPlayerEndingLevel(PlayerEndingLevelEventArgs ev) =>
        PlayerEndingLevel?.Invoke(ev);

    /// <summary>
    /// Called before the player jumps.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerJumpingEventArgs" /> instance.</param>
    public static void OnPlayerJumping(PlayerJumpingEventArgs ev) =>
        PlayerJumping?.Invoke(ev);

    /// <summary>
    /// Called before toggling noclip.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerNoClippingEventArgs" /> instance.</param>
    public static void OnPlayerNoClipping(PlayerNoClippingEventArgs ev) =>
        PlayerNoClipping?.Invoke(ev);

    /// <summary>
    /// Called before opening a menu.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerOpeningMenuEventArgs" /> instance.</param>
    public static void OnPlayerOpeningMenu(PlayerOpeningMenuEventArgs ev) =>
        PlayerOpeningMenu?.Invoke(ev);

    /// <summary>
    /// Called before the player reaches a checkpoint.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerReachingCheckpointEventArgs" /> instance.</param>
    public static void OnPlayerReachingCheckpoint(PlayerReachingCheckpointEventArgs ev) =>
        PlayerReachingCheckpoint?.Invoke(ev);

    /// <summary>
    /// Called before the player spawn is finalized.
    /// </summary>
    /// <param name="ev">The <see cref="PlayerSpawningEventArgs" /> instance.</param>
    public static void OnPlayerSpawning(PlayerSpawningEventArgs ev) =>
        PlayerSpawning?.Invoke(ev);
}
