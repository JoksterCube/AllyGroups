using System.Collections.Generic;

namespace JoksterCube.AllyGroups.Settings;

internal static class Constants
{
    internal static class Plugin
    {
        internal const string ModName = "AllyGroups";
        internal const string ModVersion = "1.0.0";
        internal const string Author = "JoksterCube";
        internal const string ModGUID = $"{Author}.{ModName}";
        internal const string Description = "Minimal ally UI elements.";
        internal const string Copyright = "Copyright ©  2025";
        internal const string Guid = "6ba3ff50-17f4-4837-9414-5c992e20d319";

        internal const string ConfigFileName = $"{ModGUID}.cfg";
    }

    internal static class DisplayMessages
    {

    }

    internal static class DebugMessages
    {
        internal const string ReadConfigCalled = "ReadConfigValues called";
        internal static readonly string ErrorLoadingConfig = $"There was an issue loading your {Plugin.ConfigFileName}";
        internal const string RequestCheckConfig = "Please check your config entries for spelling and format!";
    }

    internal static class Groups
    {
        internal static class General
        {
            internal const string Name = "1 - General";

            internal static readonly ConfigInfo Lock = new(
                "Lock Configuration",
                "If on, the configuration is locked and can be changed by server admins only.");

            internal static readonly ConfigInfo IsOn = new(
                "Is ON",
                "Plugin is currently on or off.");
        }
    }

    internal static class GameObjectNames
    {
        internal const string AllyTracker = "JoksterCube.AllyGroups.AllyTracker";
        internal const string AllyInterface = "JoksterCube.AllyGroups.AllyInterface";
        internal const string AllyContent = "JoksterCube.AllyGroups.AllyContent";
        internal const string AllyRowView = "JoksterCube.AllyGroups.AllyRowView";
        internal const string AllyIcon = "JoksterCube.AllyGroups.AllyIcon";
        internal const string AllyTitle = "JoksterCube.AllyGroups.AllyTitle";
        internal const string AllyHealth = "JoksterCube.AllyGroups.AllyHealth";
    }

    internal static class RPCNames
    {
        internal const string SetPartyState = "JoksterCube.AllyGroups.SetPartyState";
        internal const string RequestPartyState = "JoksterCube.AllyGroups.RequestPartyState";
        internal const string SetPartyColor = "JoksterCube.AllyGroups.SetPartyColor";
        internal const string RequestPartyColor = "JoksterCube.AllyGroups.RequestPartyColor";
    }

    internal static readonly Dictionary<string, string> AllyToTrophyIDMap = new()
    {
        { "Wolf", "TrophyWolf" },
        { "Asksvin", "TrophyAsksvin" },
        { "Lox", "TrophyLox" },
        { "Skeleton_Friendly", "TrophySkeleton" },
    };
}
