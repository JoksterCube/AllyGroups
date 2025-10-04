using JoksterCube.AllyGroups.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JoksterCube.AllyGroups.Domain;

internal static class Extensions
{
    internal static ZPackage ToPackage(this AllyStateMsg stateMsg)
    {
        var result = new ZPackage();
        result.Write(stateMsg.LeaderPid);
        result.Write((int)stateMsg.Version);
        result.Write(stateMsg.LastMount);

        var count = stateMsg.Followers?.Length ?? 0;
        result.Write(count);
        for (var i = 0; i < count; i++)
        {
            result.Write(stateMsg.Followers[i]);
        }
        return result;
    }

    internal static AllyStateMsg ToPartyStateMsg(this ZPackage package)
    {
        var stateMsg = new AllyStateMsg
        {
            LeaderPid = package.ReadLong(),
            Version = (uint)package.ReadInt(),
            LastMount = package.ReadZDOID()
        };

        int count = package.ReadInt();
        stateMsg.Followers = new ZDOID[count];
        for (var i = 0; i < count; i++)
        {
            stateMsg.Followers[i] = package.ReadZDOID();
        }
        return stateMsg;
    }

    internal static AllyState ToState(this AllyStateMsg stateMsg) => new()
    {
        Followers = new HashSet<ZDOID>(stateMsg.Followers ?? Array.Empty<ZDOID>()),
        LastMount = stateMsg.LastMount,
        Version = stateMsg.Version
    };

    internal static AllyStateMsg ToMessage(this AllyState state, long leaderPid) => new()
    {
        LeaderPid = leaderPid,
        Followers = state.Followers.ToArray(),
        LastMount = state.LastMount,
        Version = state.Version
    };
}
