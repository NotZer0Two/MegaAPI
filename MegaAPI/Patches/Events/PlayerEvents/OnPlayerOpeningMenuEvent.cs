namespace MegaAPI.Patches.Events.PlayerEvents;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API.Enums;
using MegaAPI.API.Events.Arguments.Player;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMenu), nameof(PlayerMenu.SetSettingsMenu))]
public class OnPlayerOpeningMenuEvent
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance)
    {
        PlayerOpeningMenuEventArgs ev = new(MenuType.Settings);
        PlayerEventsHandler.OnPlayerOpeningMenu(ev);

        return ev.IsAllowed;
    }
}

/// <summary>
/// Event for <see cref="PlayerEventsHandler.OnPlayerChangingFov"/>.
/// </summary>
[HarmonyPatch(typeof(PlayerMenu), nameof(PlayerMenu.Pause))]
public class OnPlayerOpeningMenuEventPause
{
    [HarmonyPrefix]
    private static bool Prefix(PlayerMovement __instance)
    {
        PlayerOpeningMenuEventArgs ev = new(MenuType.Pause);
        PlayerEventsHandler.OnPlayerOpeningMenu(ev);

        return ev.IsAllowed;
    }
}
