using JoksterCube.AllyGroups.Models;
using UnityEngine;
using UnityEngine.UI;

namespace JoksterCube.AllyGroups.MonoBehaviours;

internal class AllyRowView : MonoBehaviour
{
    private Image _icon;
    private Text _title;
    private Image _healthFill;

    private AllyListItem _item;
    private float _nextRefresh;

    internal void Bind(AllyListItem item)
    {
        _item = item;
        _nextRefresh = 0;

        if (_icon) _icon.sprite = _item.Icon;
        if (_title) _title.text = _item.GetDisplayName();
        UpdateHealth();
    }

    private void Update()
    {
        if (_item == null) return;

        var now = Time.time;
        if (now < _nextRefresh) return;
        _nextRefresh = now + 0.5f;

        if (_title) _title.text = _item.GetDisplayName();
        UpdateHealth();
    }

    private void UpdateHealth()
    {
        if (_healthFill) _healthFill.fillAmount = _item.GetHealth01();
    }

    public void SetRefs(Image icon, Text title, Image healthFill)
    {
        _icon = icon;
        _title = title;
        _healthFill = healthFill;
    }
}
