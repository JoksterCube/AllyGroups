using HarmonyLib;
using JoksterCube.AllyGroups.Domain;
using UnityEngine;

namespace JoksterCube.AllyGroups.Patches;

[HarmonyPatch(typeof(Hud), nameof(Hud.Awake))]
internal static class HudAwakePatch
{
    static void Postfix(Hud __instance)
    {

        AllyComponentBootstrap.Ensure(__instance);
        var titleGo = UnityEngine.Object.Instantiate(EnemyHud.instance.m_baseHud, __instance.m_rootObject.transform);
        titleGo.transform.localPosition = Vector3.zero;
    }
}
