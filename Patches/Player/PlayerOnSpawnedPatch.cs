using HarmonyLib;
using JoksterCube.AllyGroups.Domain;

namespace JoksterCube.AllyGroups.Patches;

[HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
static class PlayerOnSpawnedPatch
{
    static void Postfix(Player __instance)
    {
        Plugin.ModLogger.LogInfo($"SPAWNED {__instance.name} is me {__instance == Player.m_localPlayer}");

        if (__instance != Player.m_localPlayer) return;
        RpcManager.EnsureRegistered();
        RpcManager.PublishAndRequestPartyColors();
    }
}
