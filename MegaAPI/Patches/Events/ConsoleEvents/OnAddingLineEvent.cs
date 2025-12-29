namespace MegaAPI.Patches.Events.ConsoleEvents;

using HarmonyLib;
using Il2Cpp;
using Il2CppSystem;
using MegaAPI.API.Events.Arguments.Console;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Event for <see cref="ConsoleEventsHandler.OnAddingLine"/>.
/// </summary>
[HarmonyPatch(typeof(gameDebug), nameof(gameDebug.AddConsoleMessage))]
public class OnAddingLineEvent
{
    [HarmonyPrefix]
    private static bool Prefix(gameDebug __instance, ref string msg)
    {
        ConsoleAddingLineEventArgs ev = new ConsoleAddingLineEventArgs(msg);
        ConsoleEventsHandler.OnAddingLine(ev);

        if (!ev.IsAllowed)
            return false;

        msg = ev.Line;
        return true;
    }
}
