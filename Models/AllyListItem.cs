using JoksterCube.AllyGroups.Domain;
using UnityEngine;

namespace JoksterCube.AllyGroups.Models;

internal sealed class AllyListItem
{
    internal ZDOID Id { get; }
    internal Character Character { get; }
    internal Tameable Tameable { get; }
    internal Sprite Icon { get; }

    internal AllyListItem(ZDOID id, Character ch)
    {
        Id = id;
        Character = ch;
        Tameable = ch.GetComponent<Tameable>();
        Icon = TrophyIconResolver.GetSpriteFor(ch);
    }

    internal string GetDisplayName()
    {
        if (Tameable)
        {
            var name = Tameable.GetHoverName();
            if (!string.IsNullOrEmpty(name)) return name;
        }
        return Character?.GetHoverName() ?? string.Empty;
    }

    internal (float currentHealth, float maxHealth) GetHealth()
    {
        if (!Character) return (0, 0);
        var max = Character.GetMaxHealth();
        var current = Character.GetHealth();

        return (current, max);
    }

    internal float GetHealth01()
    {
        var (current, max) = GetHealth();
        return current / max;
    }
}
