using System;

namespace JoksterCube.AllyGroups.Models;

[Serializable]
internal struct AllyStateMsg
{
    internal long LeaderPid;
    internal ZDOID[] Followers;
    internal ZDOID LastMount;
    internal uint Version;

    internal readonly bool NoMount() => LastMount == ZDOID.None;

    internal readonly bool IsFromMe()
    {
        if (!Domain.AllyUtils.TryGetLocalLeaderPid(out var leaderPid)) return false;
        return leaderPid == LeaderPid;
    }

    internal readonly bool RefersToMount(ZDOID mountId) => LastMount.Equals(mountId);
}
