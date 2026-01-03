using MegaAPI.API.Events.Arguments.Player;

namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.FOV), MethodType.Setter)]
public class OnPlayerChangingFOVEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance, ref float value)
    {
        PlayerChangingFOVEventArgs ev = new(value);
        PlayerEventsHandler.OnPlayerChangingFov(ev);
        
        value = ev.NewFOV;
        return true;
    }
}
