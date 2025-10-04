using JoksterCube.AllyGroups.Models;
using System;
using System.Collections.Generic;

namespace JoksterCube.AllyGroups.Domain;

internal static class AllyManager
{
    private static float _nextAuditTime = 0f;
    private const float AuditInterval = 1f;

    private static readonly AllyState _currentState = new();

    internal static event Action Changed;

    internal static IReadOnlyCollection<ZDOID> Followers => _currentState.Followers;
    internal static ZDOID LastMount => _currentState.LastMount;

    internal static IReadOnlyCollection<ZDOID> FollowersSnapshot() =>
        new List<ZDOID>(_currentState.Followers);
    internal static IReadOnlyCollection<ZDOID> AlliesSnapshot() =>
        NoMount() || IsFollower(LastMount)
            ? new List<ZDOID>(_currentState.Followers)
            : new List<ZDOID>(_currentState.Followers) { _currentState.LastMount };

    internal static uint Version => _currentState.Version;

    internal static bool IsFollower(ZDOID id) => _currentState.Followers.Contains(id);
    internal static bool IsLastMount(ZDOID id) => _currentState.LastMount.Equals(id);
    internal static bool NoMount() => IsLastMount(ZDOID.None);

    private static void IncrementVersion()
    {
        _currentState.Version++;
        Changed?.Invoke();
    }

    internal static AllyStateMsg? CurrentStateMessage()
    {
        if (!AllyUtils.TryGetLocalLeaderPid(out long leaderPid)) return null;
        return _currentState.ToMessage(leaderPid);
    }
    
    internal static void SetFollowers(ICollection<ZDOID> followers)
    {
        if (_currentState.Followers.SetEquals(followers)) return;

        _currentState.Followers.Clear();
        foreach(var id in followers)
            _currentState.Followers.Add(id);

        IncrementVersion();
    }

    internal static void SetLastMount(ZDOID mountId)
    {
        if (IsLastMount(mountId)) return;
        _currentState.LastMount = mountId;
        IncrementVersion();
    }

    internal static void UnsetLastMount() =>
        SetLastMount(ZDOID.None);

    internal static void AddFollower(ZDOID id)
    {
        if (!_currentState.Followers.Add(id)) return;
        IncrementVersion();
    }

    internal static void RemoveFollower(ZDOID id)
    {
        if (!_currentState.Followers.Remove(id)) return;
        IncrementVersion();
    }

    internal static IReadOnlyCollection<(ZDOID, Character)> AllyCharacters()
    {
        var list = new List<(ZDOID, Character)>();
        if (ZNetScene.instance == null || ZDOMan.instance == null) return list;

        foreach (var id in AlliesSnapshot())
        {
            if (AllyUtils.TryGetCharacter(id, out var ch) && !ch.IsDead())
            {
                list.Add((id,ch));
            }
        }

        return list;
    }
}
