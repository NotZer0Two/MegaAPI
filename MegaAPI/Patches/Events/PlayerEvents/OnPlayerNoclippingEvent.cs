namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Events.Arguments.Player;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.SetNoClip))]
public class OnPlayerNoclippingEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance)
    {
        PlayerNoClippingEventArgs ev = new();
        PlayerEventsHandler.OnPlayerNoClipping(ev);

        return ev.IsAllowed;
    }
}
