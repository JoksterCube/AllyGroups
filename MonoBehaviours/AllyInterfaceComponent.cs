using JoksterCube.AllyGroups.Common;
using JoksterCube.AllyGroups.Domain;
using JoksterCube.AllyGroups.Models;
using JoksterCube.AllyGroups.MonoBehaviours;
using JoksterCube.AllyGroups.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static JoksterCube.AllyGroups.Settings.Constants;

namespace JoksterCube.AllyGroups.Monobehaviors;

internal class AllyInterfaceComponent : MonoBehaviour
{
    private DragNDrop _drag;
    private bool _applyingFromConfig;

    private RectTransform _root;
    private RectTransform _content;
    private VerticalLayoutGroup _vLayout;
    private ContentSizeFitter _fitter;

    private readonly List<AllyRowView> _rows = new();
    private readonly List<AllyListItem> _items = new();

    private Hud _hud;

    internal void SetHud(Hud hud) => _hud = hud;

    private void Awake()
    {
        _drag ??= gameObject.AddComponent<DragNDrop>();

        _root = (RectTransform)transform;

        BuildContent();

        ApplyFromConfig();

        RegisterEvents();

        Plugin.ModLogger.LogInfo("Order A");

        Rebuild();
    }

    private void OnDestroy()
    {
        if (!_drag) return;
        DeregisterEvents();
    }
    private void RegisterEvents()
    {
        _drag.OnPositionChanged += Save;
        _drag.OnDragEnded += Save;
        PluginConfig.AllyInterfaceAnchor.SettingChanged += OnConfigAnchorChanged;
        AllyManager.Changed += OnAllySetChanged;
    }

    private void DeregisterEvents()
    {
        _drag.OnPositionChanged -= Save;
        _drag.OnDragEnded -= Save;
        PluginConfig.AllyInterfaceAnchor.SettingChanged -= OnConfigAnchorChanged;
        AllyManager.Changed -= OnAllySetChanged;
    }

    private void OnConfigAnchorChanged(object sender, EventArgs e) =>
        ApplyFromConfig();

    private void ApplyFromConfig()
    {
        _applyingFromConfig = true;
        try
        {
            var value = PluginConfig.AllyInterfaceAnchor.Value;
            _drag.SetAnchoredPosition(value);
        }
        finally
        {
            _applyingFromConfig = false;
        }
    }

    private void Save(Vector2 anchoredPosition)
    {
        if (_applyingFromConfig) return;
        if (PluginConfig.AllyInterfaceAnchor.Value == anchoredPosition) return;

        PluginConfig.AllyInterfaceAnchor.Value = anchoredPosition;
    }

    private void BuildContent()
    {
        //_root.anchorMin = new Vector2(0, 1);
        //_root.anchorMax = new Vector2(0, 1);
        //_root.pivot = new Vector2(0, 1);
        if (_root.sizeDelta.x < 1f) _root.sizeDelta = new Vector2(320f, 40f);

        var contentGo = new GameObject(GameObjectNames.AllyContent, typeof(RectTransform)/*, typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)*/);
        contentGo.transform.SetParent(_root);
        _content = contentGo.GetComponent<RectTransform>();
        _content.localPosition = Vector2.zero;

        //_vLayout = contentGo.GetComponent<VerticalLayoutGroup>();
        //_vLayout.spacing = 6;
        //_vLayout.childControlHeight = true;
        //_vLayout.childControlWidth = true;
        //_vLayout.childForceExpandHeight = false;
        //_vLayout.childForceExpandWidth = true;
        //_vLayout.padding = new RectOffset(6, 6, 6, 6);

        //_fitter = contentGo.GetComponent<ContentSizeFitter>();
        //_fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        //_fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        _content.anchorMin = new Vector2(0, 1);
        _content.anchorMax = new Vector2(0, 1);
        _content.pivot = new Vector2(0, 1);
    }
    private void OnAllySetChanged() => Rebuild();

    private void Rebuild()
    {
        _items.Clear();
        foreach (var (id, ch) in AllyManager.AllyCharacters())
        {
            _items.Add(new AllyListItem(id, ch));
        }

        while (_rows.Count < _items.Count)
            _rows.Add(CreateRow(_content));

        while (_rows.Count > _items.Count)
        {
            var last = _rows.Last();
            _rows.RemoveAt(_rows.Count - 1);
            Destroy(last);
        }

        //for (int i = 0; i < _items.Count; i++)
        //{
        //    var view = _rows[i];
        //    view.Bind(_items[i]);
        //}

        LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
    }

    private AllyRowView CreateRow(RectTransform parent)
    {
        var rowGo = new GameObject(GameObjectNames.AllyRowView, typeof(RectTransform), typeof(AllyRowView));
        rowGo.transform.SetParent(parent);
        rowGo.transform.localPosition = Vector3.zero;
        var row = rowGo.GetComponent<AllyRowView>();

        //var iconGo = new GameObject(GameObjectNames.AllyIcon, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        //iconGo.transform.SetParent(rowGo.transform, false);
        //var icon = iconGo.GetComponent<Image>();
        //icon.color = new Color(0, 0, 0, .5f);

        var titleGo = Instantiate(EnemyHud.instance.m_baseHud, _hud.m_rootObject.transform);
        titleGo.transform.localPosition = Vector3.zero;

        Plugin.ModLogger.LogInfo(titleGo.name + " children:");
        for (var i = 0; i < titleGo.transform.childCount; i++)
        {
            Plugin.ModLogger.LogInfo(titleGo.transform.GetChild(i));
        }
        //var title = titleGo.GetComponent<Text>();

        //var healthBarGo = new GameObject(GameObjectNames.AllyIcon, typeof(RectTransform), typeof(Image));
        //healthBarGo.transform.SetParent(rowGo.transform, false);
        //var healthBar = healthBarGo.GetComponent<Image>();

        //Plugin.ModLogger.LogInfo($"Icon: {icon}; Title: {title}; HealthBar: {healthBar}.");

        //row.SetRefs(icon, title, healthBar);

        return row;
    }
}
