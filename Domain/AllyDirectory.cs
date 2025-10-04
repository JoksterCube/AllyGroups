using JoksterCube.AllyGroups.Models;
using System.Collections.Generic;

namespace JoksterCube.AllyGroups.Domain;

internal static class AllyDirectory
{
    private static readonly Dictionary<long, AllyState> _map = new();
    private static readonly Dictionary<ZDOID, long> _allyToLeader = new();

    internal static IReadOnlyDictionary<long, AllyState> Map => _map;

    internal static void Upsert(AllyStateMsg stateMsg)
    {
        if (_map.TryGetValue(stateMsg.LeaderPid, out var oldState) && stateMsg.Version != 0 && stateMsg.Version <= oldState.Version) return;

        var newState = stateMsg.ToState();

        UpdateAllyToLeaderMapping(stateMsg.LeaderPid, oldState, newState);

        _map[stateMsg.LeaderPid] = newState;
    }

    internal static long ResolveLeaderPidForAlly(ZDOID followerId) =>
        _allyToLeader.TryGetValue(followerId, out var leaderPid) ? leaderPid : 0L;

    internal static void RemoveLeader(long leaderPid)
    {
        if (!_map.TryGetValue(leaderPid, out var state)) return;

        foreach (var id in state.Followers)
        {
            if (_allyToLeader.TryGetValue(id, out var allyLeaderPid) && allyLeaderPid == leaderPid)
            {
                _allyToLeader.Remove(id);
            }
        }

        if (state.LastMount != ZDOID.None && _allyToLeader.TryGetValue(state.LastMount, out var mountLeaderPid) && mountLeaderPid == leaderPid)
        {
            _allyToLeader.Remove(state.LastMount);
        }

        _map.Remove(leaderPid);
    }

    internal static void RemoveAlly(ZDOID allyId) =>
        _allyToLeader.Remove(allyId);

    internal static void Clear()
    {
        _map.Clear();
        _allyToLeader.Clear();
    }

    private static void UpdateAllyToLeaderMapping(long leaderPid, AllyState oldState, AllyState newState)
    {
        var newIds = new HashSet<ZDOID>(newState.Followers);
        if (newState.LastMount != ZDOID.None)
        {
            newIds.Add(newState.LastMount);
        }

        if (oldState != null)
        {
            foreach (var id in oldState.Followers)
            {
                if (!newIds.Contains(id)
                    && _allyToLeader.TryGetValue(id, out var pid)
                    && pid == leaderPid)
                {
                    _allyToLeader.Remove(id);
                }
            }

            if (oldState.LastMount != ZDOID.None
                && !newIds.Contains(oldState.LastMount)
                && _allyToLeader.TryGetValue(oldState.LastMount, out var mpid)
                && mpid == leaderPid)
            {
                _allyToLeader.Remove(oldState.LastMount);
            }
        }

        foreach (var id in newIds)
        {
            _allyToLeader[id] = leaderPid;
        }
    }
}
