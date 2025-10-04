using HarmonyLib;
using JoksterCube.AllyGroups.Domain;

namespace JoksterCube.AllyGroups.Patches;

[HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.OnDestroy))]
static class ZNetSceneOnDestroyPatch
{
    static void Prefix(ZNetView __instance)
    {
        if (__instance != Player.m_localPlayer) return;
        AllyComponentBootstrap.Clear();
    }
}
