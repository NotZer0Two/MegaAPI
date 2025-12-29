namespace MegaAPI.API;

using Il2Cpp;
using Il2CppPlayer.SoundManager;
using UnityEngine;

/// <summary>
/// The wrapper representing the in-game players.
/// </summary>
public static class Player
{
    /// <summary>
    /// Gets the <see cref="PlayerExtraMovement"/> of the player.
    /// </summary>
    public static PlayerExtraMovement PlayerExtraMovement { get; internal set; }

    /// <summary>
    /// Gets the <see cref="PlayerMovement"/> of the player.
    /// </summary>
    public static PlayerMovement PlayerMovement { get; internal set; }

    /// <summary>
    /// Gets the <see cref="PlayerMenu"/> of the player.
    /// </summary>
    public static PlayerMenu PlayerMenu { get; internal set; }

    /// <summary>
    /// Gets the <see cref="getPlayerName"/> of the player.
    /// </summary>
    public static getPlayerName GetPlayerName { get; internal set; }

    /// <summary>
    /// Gets the <see cref="SoundManager"/> of the player.
    /// </summary>
    public static SoundManager SoundManager { get; internal set; }

    /// <summary>
    /// Gets the encapsulated <see cref="UnityEngine.GameObject"/>.
    /// </summary>
    public static GameObject GameObject { get; internal set; }

    /// <summary>
    /// Gets the <see cref="PlayerMovement"/>'s <see cref="UnityEngine.Transform"/>.
    /// </summary>
    public static Transform Transform => PlayerMovement.transform;

    /// <summary>
    /// Gets or sets the player's FOV.
    /// </summary>
    public static float FOV
    {
        get => PlayerMovement.FOV;
        set => PlayerMovement.FOV = value;
    }

    /// <summary>
    /// Gets or sets the player's Sensitivity.
    /// </summary>
    public static float Sensitivity
    {
        get => PlayerMovement.Sensitivity;
        set => PlayerMovement.SetSensitivity(value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the player has noclip.
    /// </summary>
    public static bool Noclip
    {
        get => PlayerMovement.noClip;
        set => PlayerMovement.SetNoClip(value);
    }

    /// <summary>
    /// Gets a value indicating whether the player is crouching.
    /// </summary>
    public static bool IsCrouching => PlayerMovement.crouching;

    /// <summary>
    /// Sets the player gravity.
    /// </summary>
    /// <param name="gravity">the gravity the player can get added.</param>
    public static void SetGravity(float gravity)
    {
        if (gravity == 1.0)
        {
            PlayerMovement.extraGravity = false;
        }

        PlayerMovement.extraGravity = true;
        PlayerMovement.extraGravityStrength = gravity;
    }
}
