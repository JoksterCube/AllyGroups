using HarmonyLib;
using JoksterCube.AllyGroups.Domain;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JoksterCube.AllyGroups.Patches;

[HarmonyPatch(typeof(EnemyHud), nameof(EnemyHud.UpdateHuds))]
static class EnemyHudUpdateHudsPatch
{
    private static readonly Color _defaultBarColor = new(0.264f, 1.000f, 0.125f, 1.000f);
    private static readonly Color _defaultNameColor = Color.white;

    static void Postfix(EnemyHud __instance)
    {
        if (!Player.m_localPlayer) return;

        var src = __instance?.m_huds;
        if (src == null) return;

        var entries = new List<KeyValuePair<Character, EnemyHud.HudData>>(src);

        foreach (var entry in entries)
        {
            var ch = entry.Key;
            var data = entry.Value;
            if (!ch || ch.IsDead() || data == null) continue;

            var healthBar = data.m_healthFastFriendly?.m_barImage;
            var nameLabel = data.m_name;

            if (!healthBar && !nameLabel) continue;

            //var zdo = ch.m_nview?.GetZDO();
            //if (zdo == null)
            //{
            //    RestoreDefaults(healthBar, nameLabel);
            //    continue;
            //}

            //var leaderPid = TryGetLeaderId(zdo.m_uid);

            //if (leaderPid != 0L && AllyColorDirectory.TryGet(leaderPid, out var partyColor))
            //{
            //    ApplyPartyColor(healthBar, nameLabel, partyColor);
            //}
            //else
            //{
            //    RestoreDefaults(healthBar, nameLabel);
            //}
        }
    }

    private static long TryGetLeaderId(ZDOID id)
    {
        if (TryGetCurrentRides(id, out var riderPid))
        {
            //Plugin.ModLogger.LogInfo($"RiderPid: {riderPid}");
            return riderPid;
        }

        if (TryGetFromLocalParty(id, out var myPid))
        {
            //Plugin.ModLogger.LogInfo($"MyPid: {myPid}");
            return myPid;
        }

        if (TryGetFromAllyDirectory(id, out var leaderPid))
        {
            //Plugin.ModLogger.LogInfo($"LeaderPid: {leaderPid}");
            return leaderPid;
        }

        return 0L;
    }

    private static bool TryGetFromLocalParty(ZDOID id, out long leaderPid)
    {
        leaderPid = 0L;
        return (AllyManager.IsFollower(id) || AllyManager.IsLastMount(id)) && Domain.AllyUtils.TryGetLocalLeaderPid(out leaderPid);
    }

    private static bool TryGetFromAllyDirectory(ZDOID id, out long leaderPid)
    {
        leaderPid = AllyDirectory.ResolveLeaderPidForAlly(id);
        return leaderPid != 0L;
    }

    private static bool TryGetCurrentRides(ZDOID id, out long riderPid) =>
        AllyUtils.TryGetRiderPid(id, out riderPid);

    private static void ApplyPartyColor(Image healthBar, TextMeshProUGUI nameLabel, Color partyColor)
    {
        if (healthBar && healthBar.color != partyColor) healthBar.color = partyColor;
        if (nameLabel && nameLabel.color != partyColor) nameLabel.color = partyColor;
    }

    private static void RestoreDefaults(Image healthBar, TextMeshProUGUI nameLabel)
    {
        if (healthBar && healthBar.color != _defaultBarColor) healthBar.color = _defaultBarColor;
        if (nameLabel && nameLabel.color != _defaultNameColor) nameLabel.color = _defaultNameColor;
    }
}
