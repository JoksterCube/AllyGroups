using JoksterCube.AllyGroups.Settings;
using System.Collections.Generic;
using UnityEngine;

namespace JoksterCube.AllyGroups.Domain;

internal static class AllyColorDirectory
{
    private static readonly Dictionary<long, Color> _map = new();

    internal static void AddSelf()
    {
        var me = Player.m_localPlayer;
        var zdo = me?.m_nview?.GetZDO();
        if (me == null || zdo == null || ZNet.instance == null) return;

        long myPid = zdo.GetLong(ZDOVars.s_playerID);
        if (myPid == 0L) return;

        Add(myPid, PluginConfig.PartyColor.Value);
    }

    internal static void Add(long leaderPid, Color color) =>
        _map[leaderPid] = color;

    internal static void Remove(long leaderPid) =>
        _map.Remove(leaderPid);

    internal static bool TryGet(long leaderPid, out Color color) =>
        _map.TryGetValue(leaderPid, out color);

    internal static Color Get(long leaderPid, Color fallbackColor) =>
        _map.TryGetValue(leaderPid, out var color) ? color : fallbackColor;

    internal static void Clear() => _map.Clear();

    internal static IReadOnlyDictionary<long, Color> Map => _map;
}