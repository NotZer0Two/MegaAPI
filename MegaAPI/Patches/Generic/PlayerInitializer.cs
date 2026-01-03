namespace MegaAPI.Patches.Generic;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API;
using MegaAPI.API.Events.Handlers;

/// <summary>
/// Loads the player movement.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.Init))]
public class PlayerInitializer
{
    [HarmonyPostfix]
    private static void Postfix(PlayerMovement __instance)
    {
        Player.Instance = new Player(__instance);
        PlayerEventsHandler.OnPlayerSpawning(new());
    }
}

/// <summary>
/// Destroys the instance of the player.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.OnDestroy))]
public class PlayerDestroyer
{
    [HarmonyPostfix]
    private static void Postfix(PlayerMovement __instance)
    {
        Player.Instance = null;
    }
}
