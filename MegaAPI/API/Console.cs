namespace MegaAPI.API;

using Il2Cpp;
using MegaAPI.API.Interfaces;

/// <summary>
/// Wrapper for <see cref="gameDebug"/>.
/// </summary>
public class Console : IWrapper<gameDebug>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Console"/> class.
    /// </summary>
    /// <param name="consoleBase">Base component of the console.</param>
    internal Console(gameDebug consoleBase)
    {
        Base = consoleBase;
    }

    /// <summary>
    /// Gets the current instance of the Console.
    /// </summary>
    /// <remarks>It can be null.</remarks>
    public static Console Instance { get; internal set; }

    /// <inheritdoc />
    public gameDebug Base { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the player is cheating.
    /// </summary>
    public bool Cheats
    {
        get => Base.CheatsEnabled;
        set => Base.SetCheatsEnabled(value);
    }

    /// <summary>
    /// Sends commands as the player.
    /// </summary>
    /// <param name="command">Command to send.</param>
    public void SendCommand(string command) => Base.HandleConsoleCommand(command);

    /// <summary>
    /// Sends a message to the player.
    /// </summary>
    /// <param name="message">Adds a message to the console.</param>
    public void AddMessage(string message) => Base.AddConsoleMessage(message);
}
