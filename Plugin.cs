using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using JoksterCube.AllyGroups.Domain;
using JoksterCube.AllyGroups.Settings;
using ServerSync;
using System.IO;
using System.Reflection;
using UnityEngine;
using static JoksterCube.AllyGroups.Settings.Constants;
using static JoksterCube.AllyGroups.Settings.Constants.Plugin;

namespace JoksterCube.AllyGroups;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
    internal static Plugin Instance;

    internal static string ConnectionError = string.Empty;

    private readonly string ConfigFileFullPath = Paths.ConfigPath + Path.DirectorySeparatorChar + ConfigFileName;

    private readonly Harmony _harmony = new(ModGUID);

    public static readonly ManualLogSource ModLogger = BepInEx.Logging.Logger.CreateLogSource(ModName);

    private static readonly ConfigSync ConfigSync = new(ModGUID)
    {
        DisplayName = ModName,
        CurrentVersion = ModVersion,
        MinimumRequiredVersion = ModVersion
    };

    public void Awake()
    {
        Instance = this;

        PluginConfig.Build(Config, ConfigSync);

        Assembly assembly = Assembly.GetExecutingAssembly();
        _harmony.PatchAll(assembly);
        SetupWatcher();
    }

    public void Update() => InputManager.Update(this);

    private void OnDestroy() => Config.Save();

    private void SetupWatcher()
    {
        FileSystemWatcher watcher = new(Paths.ConfigPath, ConfigFileName);
        watcher.Changed += ReadConfigValues;
        watcher.Created += ReadConfigValues;
        watcher.Renamed += ReadConfigValues;
        watcher.IncludeSubdirectories = true;
        watcher.SynchronizingObject = ThreadingHelper.SynchronizingObject;
        watcher.EnableRaisingEvents = true;
    }

    private void ReadConfigValues(object sender, FileSystemEventArgs e)
    {
        if (!File.Exists(ConfigFileFullPath)) return;
        try
        {
            ModLogger.LogDebug(DebugMessages.ReadConfigCalled);
            Config.Reload();
        }
        catch
        {
            ModLogger.LogError(DebugMessages.ErrorLoadingConfig);
            ModLogger.LogError(DebugMessages.RequestCheckConfig);
        }
    }

    // Optional: simple on-screen debug to prove it works
    void OnGUI()
    {

        if (Player.m_localPlayer == null) return;

        var list = AllyManager.AllyCharacters();

        var style = new GUIStyle(GUI.skin.label) { fontSize = 22 };
        GUILayout.BeginArea(new Rect(20, 200, 1000, 800), GUI.skin.box);
        GUILayout.Label($"Followers: {list.Count}", style);
        foreach (var (id, ch) in list)
        {
            var name = ch.GetComponent<Tameable>().GetHoverName();
            var hp = ch.GetHealth();
            var hpMax = ch.GetMaxHealth();
            GUILayout.Label($"{(string.IsNullOrEmpty(name) ? ch.name : name)}  {hp:F0}/{hpMax:F0}", style);
        }
        GUILayout.Label($"Other team Followers: {list.Count}", style);
        foreach (var e in AllyDirectory.Map)
        {
            GUILayout.Label($"ID: {e.Key}; {e.Value}", style);
        }


        GUILayout.Label($"Party Colors: {AllyColorDirectory.Map.Count}", style);
        foreach (var kv in AllyColorDirectory.Map)
        {
            GUILayout.Label($"ID: {kv.Key} Color: {kv.Value}", style);
        }

        GUILayout.EndArea();
    }
}