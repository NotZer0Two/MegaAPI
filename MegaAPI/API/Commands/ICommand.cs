namespace MegaAPI.API.Commands;

/// <summary>
/// Command interface.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Gets the name of the command.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the description of the command.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Gets the alias of a command.
    /// </summary>
    string[] Aliases { get; }

    /// <summary>
    /// Executes the command.
    /// </summary>
    /// <param name="arguments">argument which the player input.</param>
    /// <param name="response">the response to give to the player.</param>
    /// <returns>if the command ran.</returns>
    bool Execute(string[] arguments, out string response);
}
