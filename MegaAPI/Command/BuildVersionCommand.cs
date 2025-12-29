namespace MegaAPI.Command;

using MegaAPI.API.Commands;

/// <inheritdoc />
public class BuildVersionCommand : ICommand
{
    /// <inheritdoc />
    public string Name { get; } = "buildversion";

    /// <inheritdoc />
    public string Description { get; } = "the version of the mod loader";

    /// <inheritdoc />
    public string[] Aliases { get; } = ["buildinfo", "build"];

    /// <inheritdoc />
    public bool Execute(string[] arguments, out string response)
    {
        response = $"Currently running MegaAPI v{MegaAPIPlugin.Instance.Info.Version}";
        return true;
    }
}
