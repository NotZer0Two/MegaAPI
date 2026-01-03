namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Events.Arguments.Player;
using MegaAPI.API.Events.Handlers;
using UnityEngine;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.HandleCheckpoint))]
public class OnPlayerReachingCheckpointEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance, Collider other)
    {
        PlayerReachingCheckpointEventArgs ev = new(other);
        PlayerEventsHandler.OnPlayerReachingCheckpoint(ev);

        return ev.IsAllowed;
    }
}
