#pragma warning disable SA1313

namespace MegaAPI.Patches.Commands;

using System;
using System.Linq;
using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Commands;
using MegaAPI.API.Events.Arguments.Console;
using MegaAPI.API.Events.Handlers;
using MelonLoader;

/// <summary>
/// Loads the custom commands.
/// </summary>
[HarmonyPatch(typeof(gameDebug), nameof(gameDebug.HandleConsoleCommand))]
public class HandleConsoleCustomCommand
{
    [HarmonyPrefix]
    private static bool Prefix(gameDebug __instance, ref string commandLine)
    {
        string[] parts = commandLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return true;

        string commandName = parts[0].ToLowerInvariant();
        string[] args = parts.Length > 1 ? parts[1..] : [];

        ConsoleExecutingCommandEventArgs ev = new(commandName, args);
        ConsoleEventsHandler.OnExecutingCommand(ev);

        commandName = ev.Command;
        args = ev.Arguments;

        if (!ev.IsAllowed)
            return false;

        commandLine = commandName + string.Join(" ", args);

        ICommand matchingCommand = MegaAPIPlugin.CustomCommands.FirstOrDefault(cmd =>
            cmd.Name?.ToLowerInvariant() == commandName || cmd.Aliases.Contains(commandName));

        if (matchingCommand == null)
            return true;

        try
        {
            bool execute = matchingCommand.Execute(args, out string response);
            __instance.AddConsoleMessage($"> {commandName}");
            __instance.AddConsoleMessage(execute
                ? $"[{commandName}] {response}"
                : $"[{commandName}] returned an error: {response}");
            return false;
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"Command '{commandName}' failed: {ex.Message}");
            return true;
        }
    }
}
