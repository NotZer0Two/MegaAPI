namespace MegaAPI.Patches.Generic;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API;

/// <summary>
/// Loads the player movement.
/// </summary>
[HarmonyPatch(typeof(gameDebug), nameof(gameDebug.Awake))]
public class ConsoleInitializer
{
    [HarmonyPostfix]
    private static void Postfix(gameDebug __instance)
    {
        Console.Instance = new Console(__instance);
    }
}

/// <summary>
/// Destroys the instance of the player.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.OnDestroy))]
public class ConsoleDestroyer
{
    [HarmonyPostfix]
    private static void Postfix(PlayerMovement __instance)
    {
        Console.Instance = null;
    }
}
