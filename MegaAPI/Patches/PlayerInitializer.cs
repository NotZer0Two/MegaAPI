namespace MegaAPI.Patches;

using HarmonyLib;
using Il2Cpp;
using MegaAPI.API;

/// <summary>
/// Loads the custom commands.
/// </summary>
[HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.Init))]
public class PlayerInitializer
{
    [HarmonyPostfix]
    private static void Postfix(PlayerMovement __instance)
    {
        Player.PlayerMovement = __instance;
        Player.PlayerExtraMovement = __instance.extraMovement;
        Player.PlayerMenu = __instance.playerMenu.GetComponent<PlayerMenu>();
        Player.GameObject = __instance.gameObject;

        Player.SetGravity(-50);
    }
}
