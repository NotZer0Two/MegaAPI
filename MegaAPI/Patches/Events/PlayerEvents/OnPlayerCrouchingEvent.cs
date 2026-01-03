namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Events.Arguments.Player;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.StartCrouch))]
public class OnPlayerCrouchingEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance)
    {
        PlayerCrouchingEventArgs ev = new();
        PlayerEventsHandler.OnPlayerCrouching(ev);

        return ev.IsAllowed;
    }
}
