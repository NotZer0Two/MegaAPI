namespace MegaAPI.API;

using Il2Cpp;
using Il2CppPlayer.SoundManager;
using MegaAPI.API.Interfaces;
using UnityEngine;

/// <summary>
/// The wrapper representing the in-game players.
/// </summary>
public class Player : IWrapper<PlayerMovement>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Player"/> class.
    /// </summary>
    /// <param name="playerBase">Base component of the player.</param>
    internal Player(PlayerMovement playerBase)
    {
        Base = playerBase;
        PlayerExtraMovement = Base.extraMovement;
        PlayerMenu = Base.playerMenu.GetComponent<PlayerMenu>();
        GameObject = playerBase.gameObject;
    }

    /// <summary>
    /// Gets the current instance of the player.
    /// </summary>
    /// <remarks>It can be null.</remarks>
    public static Player Instance { get; internal set; }

    /// <summary>
    /// Gets a value indicating whether the game is paused.
    /// </summary>
    public static bool IsPaused => PlayerMenu.GameIsPaused;

    /// <inheritdoc />
    public PlayerMovement Base { get; }

    /// <summary>
    /// Gets the <see cref="PlayerExtraMovement"/> of the player.
    /// </summary>
    public PlayerExtraMovement PlayerExtraMovement { get; internal set; }

    /// <summary>
    /// Gets the <see cref="PlayerMenu"/> of the player.
    /// </summary>
    public PlayerMenu PlayerMenu { get; internal set; }

    /// <summary>
    /// Gets the <see cref="SoundManager"/> of the player.
    /// </summary>
    public SoundManager SoundManager { get; internal set; }

    /// <summary>
    /// Gets the encapsulated <see cref="UnityEngine.GameObject"/>.
    /// </summary>
    public GameObject GameObject { get; internal set; }

    /// <summary>
    /// Gets the <see cref="PlayerMovement"/>'s <see cref="UnityEngine.Transform"/>.
    /// </summary>
    public Transform Transform => Base.transform;

    /// <summary>
    /// Gets or sets the player's FOV.
    /// </summary>
    public float FOV
    {
        get => Base.FOV;
        set => Base.FOV = value;
    }

    /// <summary>
    /// Gets or sets the player's Sensitivity.
    /// </summary>
    public float Sensitivity
    {
        get => Base.Sensitivity;
        set => Base.SetSensitivity(value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the player has noclip.
    /// </summary>
    public bool Noclip
    {
        get => Base.noClip;
        set => Base.SetNoClip(value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the player has cinematic camera.
    /// </summary>
    public bool CinematicCamera
    {
        get => Base.cinematicCamera;
        set => Base.SetCinematicCamera(value);
    }

    /// <summary>
    /// Gets or sets the max speed possible to reach before it gets countered. <seealso cref="PlayerMovement.CounterMovement"/>
    /// </summary>
    public float MaxSpeedGround
    {
        get => Base.maxSpeedNormal;
        set
        {
            Base.maxSpeedNormal = value;
            Console.Instance.Cheats = true;
        }
    }

    /// <summary>
    /// Gets or sets the max speed possible to reach before it gets countered. <seealso cref="PlayerMovement.CounterMovement"/>
    /// </summary>
    public float MaxSpeedAir
    {
        get => Base.maxSpeedAir;
        set
        {
            Base.maxSpeedAir = value;
            Console.Instance.Cheats = true;
        }
    }

    /// <summary>
    /// Gets or sets the current speed.
    /// </summary>
    /// <remarks>Try to not set the speed because you could encounter problems with the <see cref="PlayerMovement.CounterMovement"/>.</remarks>
    public float Speed
    {
        get => Base.speed;
        set
        {
            Base.speed = value;
            Console.Instance.Cheats = true;
        }
    }

    /// <summary>
    /// Gets or sets the current jump force.
    /// </summary>
    /// <remarks>Try to not set the speed because you could encounter problems with the <see cref="PlayerMovement.CounterMovement"/>.</remarks>
    public float JumpForce
    {
        get => Base.jumpForce;
        set
        {
            Base.jumpForce = value;
            Console.Instance.Cheats = true;
        }
    }

    /// <summary>
    /// Gets or sets the current wall run tilt.
    /// </summary>
    /// <remarks>a value less or equal to 0 will make the tilt disable.</remarks>
    public float Tilt
    {
        get => PlayerExtraMovement.Tilt;
        set
        {
            if (value <= 0)
            {
                PlayerExtraMovement.SetWallRunTiltEnabled(false);
                return;
            }

            PlayerExtraMovement.SetWallRunTiltEnabled(true);
            PlayerExtraMovement.Tilt = value;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the player is dead.
    /// </summary>
    public float CurrentCheckpoint => Base.checkpoint;

    /// <summary>
    /// Gets a value indicating whether the player is dead.
    /// </summary>
    public float CurrentLevel => Base.level;

    /// <summary>
    /// Gets a value indicating whether the player is crouching.
    /// </summary>
    public bool IsCrouching => Base.crouching;

    /// <summary>
    /// Gets a value indicating whether the player is grounded.
    /// </summary>
    public bool IsGrounded => Base.grounded;

    /// <summary>
    /// Gets a value indicating whether the player is grounded.
    /// </summary>
    public bool IsJumping => !Base.grounded;

    /// <summary>
    /// Gets a value indicating whether the player is on a slope.
    /// </summary>
    public bool IsOnSlope => Base.onSlope;

    /// <summary>
    /// Gets a value indicating whether the player is wall running.
    /// </summary>
    public bool IsWallRunning => PlayerExtraMovement.isWallRunning;

    /// <summary>
    /// Gets a value indicating whether the player is wall jumping.
    /// </summary>
    public bool IsWallJumping => PlayerExtraMovement.isWallJumping;

    /// <summary>
    /// Gets a value indicating whether the player is wall running tilt enabled.
    /// </summary>
    public bool IsTiltEnabled => PlayerExtraMovement.IsWallRunTiltEnabled;

    /// <summary>
    /// Gets a value indicating whether the player is dead.
    /// </summary>
    public bool IsDead => Base.dead;

    /// <summary>
    /// Gets a value indicating whether the game is restarting.
    /// </summary>
    public bool IsRestarting => PlayerMenu.isRestarting;

    /// <summary>
    /// Gets a value indicating whether the player has open settings menu.
    /// </summary>
    public bool IsSettingOpen => PlayerMenu.settingsMenuOn;

    /// <summary>
    /// Sets the player gravity.
    /// </summary>
    /// <param name="gravity">the gravity the player can get added.</param>
    public void SetGravity(float gravity)
    {
        if (gravity <= 1)
        {
            Base.extraGravity = false;
        }

        Base.extraGravity = true;
        Base.extraGravityStrength = gravity;
    }

    /// <summary>
    /// Trigger a Fade In animation for the player.
    /// </summary>
    /// <param name="duration">the duration of the fade in animation.</param>
    public void FadeIn(float duration) => Base.FadeIn(duration);

    /// <summary>
    /// Forces the player to crouch.
    /// </summary>
    /// <param name="KeepMovement">Keeps the movement of the player.</param>
    public void ForceCrouch(bool KeepMovement = true) => Base.StartCrouch(KeepMovement);

    /// <summary>
    /// Forces the player to Jump.
    /// </summary>
    public void ForceJump() => Base.Jump();

    /// <summary>
    /// Forces the player to die.
    /// </summary>
    /// <param name="withMessage">if the player should die with the message or not.</param>
    public void Kill(bool withMessage = true) => PlayerMenu.Die(withMessage);

    /// <summary>
    /// Opens the setting menu for the player.
    /// </summary>
    /// <param name="mode">if the menu should be open or closed.</param>
    public void OpenSettings(bool mode)
    {
        if (mode)
            PlayerMenu.SetSettingsMenu(true);
        else
            PlayerMenu.ToggleSettingsMenu();
    }

    /// <summary>
    /// Pauses the player.
    /// </summary>
    public void Pause() => PlayerMenu.Pause();

    /// <summary>
    /// Resume the player.
    /// </summary>
    public void Resume() => PlayerMenu.Resume();

    /// <summary>
    /// makes the player go to the menu.
    /// </summary>
    public void BackToMenu() => PlayerMenu.backToMenu();

    /// <summary>
    /// Makes the player retry the current level and checkpoint.
    /// </summary>
    public void Retry() => PlayerMenu.retry();

    /// <summary>
    /// Makes the player restart the level.
    /// </summary>
    public void RestartLevel() => PlayerMenu.restartLevel();

    /// <summary>
    /// Makes the player stop all audio sources.
    /// </summary>
    public void StopAllAudio() => PlayerMenu.StopAllAudio();

    /// <summary>
    /// Makes the player able to hear all audio sources.
    /// </summary>
    public void ResumeAllAudio() => PlayerMenu.ResumeAllAudio();

    /// <summary>
    /// Disables the crosshair.
    /// </summary>
    public void DisableCrosshair() => PlayerMenu.ForceDisableCrosshair();

    /// <summary>
    /// Enables the crosshair.
    /// </summary>
    public void EnableCrosshair() => PlayerMenu.ForceEnableCrosshair();

    /// <summary>
    /// Shake the player's camera.
    /// </summary>
    /// <param name="velocity">the velocity the camera should shake for.</param>
    public void ShakeCamera(float velocity) => SoundManager.HandleCameraShake(velocity);

    /// <summary>
    /// Plays the death sound for the player.
    /// </summary>
    /// <param name="water">if the sound played should be the one for water.</param>
    public void DeathSound(bool water = false) => SoundManager.DeathSound(water);

    /// <summary>
    /// Plays the jump sound for the player.
    /// </summary>
    public void PlayJumpSound() => SoundManager.PlayJumpSound();

    /// <summary>
    /// Plays the jump sound for the player.
    /// </summary>
    public void PlayVaultSound() => SoundManager.PlayVaultSound();

    /// <summary>
    /// Plays the sneak sound for the player.
    /// </summary>
    public void PlaySneakSound() => SoundManager.PlaySneakSound();

    /// <summary>
    /// Plays the dash sound for the player.
    /// </summary>
    public void PlayDashSound() => SoundManager.PlayDashSound();

    /// <summary>
    /// Plays the double jump sound for the player.
    /// </summary>
    public void PlayDoubleJumpSound() => SoundManager.PlayDoubleJumpSound();

    /// <summary>
    /// Plays the zoom in sound for the player.
    /// </summary>
    public void PlayZoomInSound() => SoundManager.PlayZoomInSound();

    /// <summary>
    /// Plays the zoom out sound for the player.
    /// </summary>
    public void PlayZoomOutSound() => SoundManager.PlayZoomOutSound();
}
