using JoksterCube.AllyGroups.Domain;
using System.Collections.Generic;
using UnityEngine;

namespace JoksterCube.AllyGroups.MonoBehaviours;

internal class AllyTrackerComponent : MonoBehaviour
{
    public float auditInterval = 1.0f;
    public float gracePeriod = 2.0f;

    private float _nextAudit;
    private readonly Dictionary<ZDOID, float> _lastSeenAllies = new();

    private void Update()
    {
        var now = Time.time;
        if (now < _nextAudit) return;
        _nextAudit = now + auditInterval;

        AuditFollowers(now);
        AuditMount(now);
    }

    private void AuditFollowers(float now)
    {
        var me = Player.m_localPlayer;
        if (!me) return;

        var currentlyFollowing = new HashSet<ZDOID>();

        foreach (var ch in Character.GetAllCharacters())
        {
            if (!ch || ch.IsDead() || ch.IsPlayer() || !ch.IsTamed()) continue;

            var ai = ch.GetComponent<MonsterAI>();
            var zdo = ch.m_nview?.GetZDO();
            if (ai == null || zdo == null) continue;

            if (!ch.m_nview.IsOwner()) ch.m_nview.ClaimOwnership();

            // change how claims are made

            if (ai.GetFollowTarget() == me.gameObject)
            {
                var id = zdo.m_uid;
                currentlyFollowing.Add(id);
                _lastSeenAllies[id] = now;
            }
        }

        if (_lastSeenAllies.Count > 0)
        {
            var tmpIds = new List<ZDOID>(_lastSeenAllies.Keys);
            foreach (var id in tmpIds)
            {
                if (currentlyFollowing.Contains(id)) continue;

                var seenAt = _lastSeenAllies[id];
                if (now - seenAt <= gracePeriod)
                {
                    if (!AllyUtils.TryGetCharacter(id, out var ch) || !ch.IsDead())
                    {
                        currentlyFollowing.Add(id);
                    }
                }
                else
                {
                    _lastSeenAllies.Remove(id);
                }
            }
        }

        AllyManager.SetFollowers(currentlyFollowing);
    }

    private void AuditMount(float now)
    {
        var me = Player.m_localPlayer;
        if (!me) return;

        if (me.IsRiding())
        {
            var sadle = me.m_doodadController as Sadle;
            var zdo = sadle?.m_character?.m_nview?.GetZDO();
            if (zdo != null && !AllyManager.IsLastMount(zdo.m_uid))
            {
                AllyManager.SetLastMount(zdo.m_uid);
            }
        }
        else if (!AllyManager.NoMount())
        {
            var last = AllyManager.LastMount;
            if (!AllyUtils.TryGetCharacter(last, out var ch) || ch.IsDead() || AllyUtils.IsMountRidden(last, me))
            {
                AllyManager.UnsetLastMount();
            }
        }
    }
}
