namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Events.Arguments.Player;
using MegaAPI.API.Events.Handlers;
using UnityEngine;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.HandleEnd))]
public class OnPlayerEndingLevelEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance, Collider other)
    {
        PlayerEndingLevelEventArgs ev = new(other);
        PlayerEventsHandler.OnPlayerEndingLevel(ev);

        return ev.IsAllowed;
    }
}
