using static JoksterCube.AllyGroups.Settings.Constants;
using System.Collections.Generic;
using UnityEngine;

namespace JoksterCube.AllyGroups.Domain;

internal static class TrophyIconResolver
{
    private static readonly Dictionary<string, Sprite> _spriteCache = new();
    private static Sprite _fallback;


    private const string CloneStr = "(Clone)";

    internal static Sprite GetSpriteFor(Character ch)
    {
        if (!ch) return GetFallback();

        var key = GetPrefabName(ch);
        if (string.IsNullOrEmpty(key)) return GetFallback();
        if (_spriteCache.TryGetValue(key, out var sprite)) return sprite;

        var odb = ObjectDB.instance;
        if (!odb || !AllyToTrophyIDMap.TryGetValue(key, out var trophyId)) return GetFallback();

        var go = odb.GetItemPrefab(trophyId);
        var drop = go.GetComponent<ItemDrop>();
        var icons = drop?.m_itemData?.m_shared?.m_icons;
        var icon = (icons is { Length: > 0 } && icons[0]) ? icons[0] : null;
        if (!icon) return GetFallback();

        _spriteCache.Add(key, icon);
        return icon;
    }

    private static string GetPrefabName(Character ch)
    {
        var nview = ch.m_nview;
        var zdo = nview ? nview.GetZDO() : null;
        if (zdo != null)
        {
            var hash = zdo.GetPrefab();
            if (hash != 0 && ZNetScene.instance)
            {
                var prefab = ZNetScene.instance.GetPrefab(hash);
                Plugin.ModLogger.LogInfo("HEEHEHEHH: " + prefab.name);
                if (prefab) return prefab.name;
            }
        }

        var n = ch.gameObject.name;
        return n != null && n.EndsWith(CloneStr)
            ? n.Substring(0, n.Length - CloneStr.Length).Trim()
            : n;
    }

    private static Sprite GetFallback()
    {
        if (_fallback) return _fallback;

        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.clear);
        tex.Apply();
        _fallback = Sprite.Create(tex, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 100f);
        return _fallback;
    }
}
