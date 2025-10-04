namespace JoksterCube.AllyGroups.Domain;

internal static class AllyUtils
{
    internal static bool TryGetLocalLeaderPid(out long leaderPid) =>
        TryGetLeaderPid(Player.m_localPlayer, out leaderPid);

    internal static bool TryGetLeaderPid(Player player, out long leaderPid)
    {
        leaderPid = 0L;
        var zdo = player?.m_nview?.GetZDO();
        if (!player || zdo == null) return false;

        leaderPid = zdo.GetLong(ZDOVars.s_playerID);
        return leaderPid != 0L;
    }

    internal static bool TryGetRiderPid(ZDOID mountId, out long riderPid, Player exclude = null)
    {
        riderPid = 0L;
        if (mountId == ZDOID.None) return false;

        var players = Player.GetAllPlayers();
        foreach (var p in players)
        {
            if (!p || p == exclude) continue;
            if (!p.IsRidingMount(mountId)) continue;

            return TryGetLeaderPid(p, out riderPid);
        }
        return false;
    }

    internal static bool IsMountRidden(ZDOID mountId, Player exclude = null)
    {
        if (mountId == ZDOID.None) return false;

        var players = Player.GetAllPlayers();
        for (int i = 0; i < players.Count; i++)
        {
            var p = players[i];
            if (!p || p == exclude) continue;
            if (p.IsRidingMount(mountId)) return true;
        }
        return false;
    }

    internal static bool IsRidingMount(this Player player, ZDOID mountId)
    {
        if (player == null || !player.IsRiding()) return false;

        var sadle = player.m_doodadController as Sadle;
        var mountZdo = sadle?.m_character?.m_nview?.GetZDO();

        return mountZdo != null && mountZdo.m_uid == mountId;
    }

    internal static bool TryGetCharacter(this ZDOID id,  out Character character)
    {
        character = null;
        if (id == ZDOID.None) return false;

        var znet = ZNetScene.instance;
        var zman = ZDOMan.instance;
        if (!znet || zman == null) return false;

        var zdo = zman.GetZDO(id);
        if(zdo == null ) return false;

        if(!znet.m_instances.TryGetValue(zdo, out var view) || view == null) return false;

        character = view.GetComponent<Character>();
        return character;
    }
}
