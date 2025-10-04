using BepInEx.Configuration;
using JoksterCube.AllyGroups.Common;
using ServerSync;
using UnityEngine;
using static JoksterCube.AllyGroups.Settings.Constants.Groups;

namespace JoksterCube.AllyGroups.Settings;

internal static class PluginConfig
{
    private static ConfigEntry<Toggle> _serverConfigLocked = null!;

    internal static ConfigEntry<Toggle> IsOn = null!;

    internal static ConfigEntry<Color> PartyColor = null!;
    internal static ConfigEntry<Vector2> AllyInterfaceAnchor = null!;

    internal static void Build(ConfigFile config, ConfigSync configSync)
    {
        ConfigOptions.Initialize(config, configSync);

        _serverConfigLocked = ConfigOptions.Config(General.Name, General.Lock.Name, Toggle.On, General.Lock.Description);
        _ = configSync.AddLockingConfigEntry(_serverConfigLocked);

        IsOn = ConfigOptions.Config(General.Name, General.IsOn.Name, Toggle.On, General.IsOn.Description);

        PartyColor = ConfigOptions.Config(General.Name, "color", Random.ColorHSV(), "test", false);
        AllyInterfaceAnchor = ConfigOptions.Config(General.Name, "pos", Vector2.zero, "test", false);
    }
}