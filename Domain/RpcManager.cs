using JoksterCube.AllyGroups.Commonn;
using JoksterCube.AllyGroups.Models;
using JoksterCube.AllyGroups.Settings;
using static JoksterCube.AllyGroups.Settings.Constants;

namespace JoksterCube.AllyGroups.Domain;

internal static class RpcManager
{
    internal static void EnsureRegistered()
    {
        var rpc = ZRoutedRpc.instance;
        if (rpc == null) return;

        rpc.RegisterOnce<long, int>(RPCNames.SetPartyColor, (_, leaderPid, rgba32) =>
            AllyColorDirectory.Add(leaderPid, ColorCodec.FromRGBA32(rgba32)));

        rpc.RegisterOnce(RPCNames.RequestPartyColor, (requester) =>
            PublishPartyColorToPeer(requester));

        rpc.RegisterOnce<ZPackage>(RPCNames.SetPartyState, (_, statePackage) =>
        {
            var stateMsg = statePackage.ToPartyStateMsg();
            AllyDirectory.Upsert(stateMsg);

            if (stateMsg.NoMount()) return;
            if (stateMsg.IsFromMe()) return;

            if (stateMsg.RefersToMount(AllyManager.LastMount))
            {
                AllyManager.UnsetLastMount();
            }
        });

        rpc.RegisterOnce(RPCNames.RequestPartyState, (requester) =>
            PublishStateToPeer(requester));
    }

    internal static void PublishPartyColorToPeer(long peerId) =>
        PublishPartyColorInternal(peerId);

    internal static void BroadcastPartyColor() =>
        PublishPartyColorInternal(ZRoutedRpc.Everybody);

    internal static void RequestPartyColors() =>
        ZRoutedRpc.instance?.InvokeRoutedRPC(ZRoutedRpc.Everybody, RPCNames.RequestPartyColor);

    internal static void PublishAndRequestPartyColors()
    {
        BroadcastPartyColor();
        RequestPartyColors();
    }

    internal static void PublishStateToPeer(long peerId) =>
        PublishStateInternal(peerId);

    internal static void BroadcastPartyState() =>
        PublishStateInternal(ZRoutedRpc.Everybody);

    internal static void RequestPartyStates() =>
        ZRoutedRpc.instance?.InvokeRoutedRPC(ZRoutedRpc.Everybody, RPCNames.RequestPartyState);

    internal static void PublishAndRequestPartyStates()
    {
        BroadcastPartyState();
        RequestPartyStates();
    }

    private static void PublishPartyColorInternal(long targetPeer)
    {
        var me = Player.m_localPlayer;
        var zdo = me?.m_nview?.GetZDO();
        var rpc = ZRoutedRpc.instance;
        if (me == null || zdo == null || rpc == null) return;

        long leaderPid = zdo.GetLong(ZDOVars.s_playerID);
        if (leaderPid == 0L) return;

        var color = PluginConfig.PartyColor.Value;
        int rgba32 = color.ToRGBA32();

        AllyColorDirectory.Add(leaderPid, color);
        rpc.InvokeRoutedRPC(targetPeer, RPCNames.SetPartyColor, leaderPid, rgba32);
    }

    private static void PublishStateInternal(long targetPeer)
    {
        var rpc = ZRoutedRpc.instance;
        if (rpc == null) return;

        if (AllyManager.CurrentStateMessage() is AllyStateMsg stateMsg)
        {
            rpc.InvokeRoutedRPC(targetPeer, RPCNames.SetPartyState, stateMsg.ToPackage());
        }
    }
}
