using JoksterCube.AllyGroups.Models;
using UnityEngine;

namespace JoksterCube.AllyGroups.Domain;

internal static class AllyBroadcastScheduler
{
    private const float MinIntervalSec = 0.1f;

    private static bool _dirty;
    private static float _nextSendTime;
    private static uint _lastSentVersion;

    internal static void Init()
    {
        Reset();

        AllyManager.Changed += OnChanged;
    }

    internal static void Reset()
    {
        AllyManager.Changed -= OnChanged;
        _dirty = false;
        _nextSendTime = 0f;
        _lastSentVersion = 0u;
    }

    internal static void Tick()
    {
        if (!_dirty) return;
        if (Time.time < _nextSendTime) return;
        if (!Player.m_localPlayer) return;

        if (AllyManager.CurrentStateMessage() is not AllyStateMsg stateMsg) return;

        if (stateMsg.Version == _lastSentVersion)
        {
            _dirty = false;
            return;
        }

        RpcManager.BroadcastPartyState();
        _lastSentVersion = stateMsg.Version;
        _dirty = false;
    }

    private static void OnChanged()
    {
        _dirty = true;
        _nextSendTime = Mathf.Max(_nextSendTime, Time.time + MinIntervalSec);
    }
}
